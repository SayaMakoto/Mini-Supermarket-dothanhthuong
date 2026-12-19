using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartLine> _cart = [];
        private int? _customerId;
        public FormPOS() { InitializeComponent(); ManagementFormStyle.Apply(this); }

        private async void FormPOS_Load(object? sender, EventArgs e) => await LoadProductsAsync();
        private void FormPOS_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.F9) { e.Handled = true; _ = CheckoutAsync(); } }
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddBarcodeAsync(); } }
        private async void btnAddBarcode_Click(object? sender, EventArgs e) => await AddBarcodeAsync();
        private async void btnFindCustomer_Click(object? sender, EventArgs e) => await FindCustomerAsync();
        private void btnAddSelected_Click(object? sender, EventArgs e)
        {
            if (gridProducts.CurrentRow?.DataBoundItem is ProductDto product) AddToCart(product, (int)nudQuantity.Value);
        }
        private void btnCancel_Click(object? sender, EventArgs e) { _cart.Clear(); _customerId = null; lblCustomer.Text = "Khách lẻ"; txtCustomerSearch.Clear(); BindCart(); }
        private async void btnCheckout_Click(object? sender, EventArgs e) => await CheckoutAsync();
        private void txtCashReceived_TextChanged(object? sender, EventArgs e) => UpdateChange();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7077/api/") };
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        private async Task LoadProductsAsync()
        {
            try { using var client = CreateClient(); var list = await client.GetFromJsonAsync<List<ProductDto>>("products") ?? [];
                gridProducts.DataSource = list; ConfigureProductsGrid(); }
            catch (Exception ex) { MessageBox.Show($"Không tải được sản phẩm: {ex.Message}", "Lỗi"); }
        }
        private async Task AddBarcodeAsync()
        {
            var barcode = txtBarcode.Text.Trim(); if (barcode.Length == 0) return;
            try
            {
                using var client = CreateClient();
                var list = await client.GetFromJsonAsync<List<ProductDto>>($"products/search?keyword={Uri.EscapeDataString(barcode)}") ?? [];
                var product = list.FirstOrDefault(item => item.Barcode.Equals(barcode, StringComparison.OrdinalIgnoreCase));
                if (product == null) { MessageBox.Show("Không tìm thấy mã vạch sản phẩm.", "Thông báo"); return; }
                AddToCart(product, 1); txtBarcode.Clear(); txtBarcode.Focus();
            }
            catch (Exception ex) { MessageBox.Show($"Không tìm được sản phẩm: {ex.Message}", "Lỗi"); }
        }
        private void AddToCart(ProductDto product, int quantity)
        {
            var existing = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
            if ((existing?.Quantity ?? 0) + quantity > product.StockQuantity) { MessageBox.Show("Số lượng trong giỏ vượt tồn kho.", "Thông báo"); return; }
            if (existing == null) _cart.Add(new CartLine { ProductId = product.ProductId, Barcode = product.Barcode, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = quantity, AvailableStock = product.StockQuantity });
            else existing.Quantity += quantity;
            BindCart();
        }
        private async Task FindCustomerAsync()
        {
            var keyword = txtCustomerSearch.Text.Trim();
            if (keyword.Length == 0) { _customerId = null; lblCustomer.Text = "Khách lẻ"; return; }
            try
            {
                using var client = CreateClient();
                var customers = await client.GetFromJsonAsync<List<CustomerLookupDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}") ?? [];
                var customer = customers.FirstOrDefault(item => item.PhoneNumber == keyword) ?? customers.FirstOrDefault();
                if (customer == null) { _customerId = null; lblCustomer.Text = "Không tìm thấy khách hàng"; return; }
                _customerId = customer.CustomerId; lblCustomer.Text = $"{customer.CustomerName} · {customer.PhoneNumber} · {customer.MembershipRank}";
            }
            catch (Exception ex) { MessageBox.Show($"Không tìm được khách hàng: {ex.Message}", "Lỗi"); }
        }
        private async Task CheckoutAsync()
        {
            if (_cart.Count == 0) { MessageBox.Show("Giỏ hàng đang trống.", "Thông báo"); return; }
            if (!decimal.TryParse(txtCashReceived.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var cash) &&
                !decimal.TryParse(txtCashReceived.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out cash))
            { MessageBox.Show("Nhập số tiền khách đưa hợp lệ.", "Thông báo"); return; }
            var total = _cart.Sum(item => item.UnitPrice * item.Quantity);
            if (cash < total) { MessageBox.Show("Tiền khách đưa chưa đủ thanh toán.", "Thông báo"); return; }
            try
            {
                using var client = CreateClient();
                using var response = await client.PostAsJsonAsync("orders/checkout", new { customerId = _customerId, cashReceived = cash,
                    items = _cart.Select(item => new { productId = item.ProductId, quantity = item.Quantity }).ToList() });
                if (!response.IsSuccessStatusCode) { var error = await response.Content.ReadAsStringAsync(); MessageBox.Show($"Thanh toán thất bại ({(int)response.StatusCode}).\n{error}", "Lỗi"); return; }
                var result = await response.Content.ReadFromJsonAsync<CheckoutResult>();
                MessageBox.Show($"Đã thanh toán hóa đơn #{result?.OrderId}.\nTổng tiền: {total:N0} ₫\nTiền thối: {cash - total:N0} ₫", "Thanh toán thành công");
                btnCancel_Click(this, EventArgs.Empty); txtCashReceived.Clear(); await LoadProductsAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Không thể hoàn tất thanh toán: {ex.Message}", "Lỗi"); }
        }
        private void BindCart()
        {
            gridCart.DataSource = null; gridCart.DataSource = _cart.Select(item => new { item.Barcode, item.ProductName, item.Quantity, UnitPrice = item.UnitPrice, Subtotal = item.UnitPrice * item.Quantity }).ToList();
            if (gridCart.Columns.Count > 0) { gridCart.Columns["Barcode"]!.HeaderText = "Mã vạch"; gridCart.Columns["ProductName"]!.HeaderText = "Sản phẩm"; gridCart.Columns["Quantity"]!.HeaderText = "Số lượng"; gridCart.Columns["UnitPrice"]!.HeaderText = "Đơn giá"; gridCart.Columns["Subtotal"]!.HeaderText = "Thành tiền"; gridCart.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N0"; gridCart.Columns["Subtotal"]!.DefaultCellStyle.Format = "N0"; }
            lblTotal.Text = $"Tổng: {_cart.Sum(item => item.UnitPrice * item.Quantity):N0} ₫"; UpdateChange();
        }
        private void UpdateChange()
        {
            var total = _cart.Sum(item => item.UnitPrice * item.Quantity);
            var parsed = decimal.TryParse(txtCashReceived.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var cash) || decimal.TryParse(txtCashReceived.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out cash);
            lblChange.Text = $"Tiền thối: {(parsed ? cash - total : 0):N0} ₫";
        }
        private void ConfigureProductsGrid()
        {
            if (gridProducts.Columns.Count == 0) return;
            gridProducts.Columns[nameof(ProductDto.ProductId)]!.Visible = false; gridProducts.Columns[nameof(ProductDto.CategoryId)]!.Visible = false;
            gridProducts.Columns[nameof(ProductDto.Barcode)]!.HeaderText = "Mã vạch"; gridProducts.Columns[nameof(ProductDto.ProductName)]!.HeaderText = "Sản phẩm";
            gridProducts.Columns[nameof(ProductDto.Price)]!.HeaderText = "Giá"; gridProducts.Columns[nameof(ProductDto.Price)]!.DefaultCellStyle.Format = "N0";
            gridProducts.Columns[nameof(ProductDto.StockQuantity)]!.HeaderText = "Tồn"; gridProducts.Columns[nameof(ProductDto.CategoryName)]!.HeaderText = "Danh mục";
        }
        private sealed class CartLine { public int ProductId { get; set; } public string Barcode { get; set; } = ""; public string ProductName { get; set; } = ""; public decimal UnitPrice { get; set; } public int Quantity { get; set; } public int AvailableStock { get; set; } }
        private sealed class CustomerLookupDto { public int CustomerId { get; set; } public string CustomerName { get; set; } = ""; public string PhoneNumber { get; set; } = ""; public string MembershipRank { get; set; } = ""; }
        private sealed class CheckoutResult { public int OrderId { get; set; } }
    }
}
