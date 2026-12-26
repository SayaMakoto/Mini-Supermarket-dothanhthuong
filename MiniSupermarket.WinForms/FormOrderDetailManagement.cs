using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderDetailManagement : Form
    {
        private bool _lookupsLoaded;
        public FormOrderDetailManagement()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
            if (SessionManager.CurrentRole == "Cashier")
            {
                foreach (var control in new Control[] { lblId, txtDetailId, lblOrder, cboOrder, lblProduct, cboProduct, lblQuantity, txtQuantity, lblUnitPrice, txtUnitPrice, lblSubtotal, txtSubtotal, btnAdd, btnUpdate, btnDelete, btnClear })
                    control.Visible = false;
                dgvDetails.Location = new Point(12, 58);
                dgvDetails.Size = new Size(ClientSize.Width - 24, ClientSize.Height - 70);
                dgvDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        private async void FormOrderDetailManagement_Load(object? sender, EventArgs e)
        {
            btnDelete.Enabled = SessionManager.CurrentRole == "Admin";
            if (SessionManager.CurrentRole == "Admin") await LoadLookupsAsync();
            _lookupsLoaded = true;
            await LoadDetailsAsync();
        }

        private static HttpClient Client()
        {
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7077/api/") };
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        private async Task LoadLookupsAsync()
        {
            try
            {
                using var client = Client();
                var orders = await client.GetFromJsonAsync<List<OrderDto>>("orders") ?? [];
                var orderOptions = orders.Select(order => new OrderOption(order.OrderId,
                    $"#{order.OrderId} - {order.CustomerName} - {order.TotalAmount:N0}")).ToList();
                orderOptions.Insert(0, new OrderOption(0, "Tất cả hóa đơn"));
                cboOrder.DataSource = orderOptions;
                cboOrder.DisplayMember = nameof(OrderOption.DisplayName);
                cboOrder.ValueMember = nameof(OrderOption.OrderId);

                var products = await client.GetFromJsonAsync<List<ProductDto>>("products") ?? [];
                cboProduct.DataSource = products;
                cboProduct.DisplayMember = nameof(ProductDto.ProductName);
                cboProduct.ValueMember = nameof(ProductDto.ProductId);
                cboProduct.SelectedValueChanged += cboProduct_SelectedValueChanged;
                UpdateProductPrice();
            }
            catch (Exception ex) { ShowError("Không tải được hóa đơn/sản phẩm", ex); }
        }

        private async Task LoadDetailsAsync()
        {
            try
            {
                using var client = Client();
                var endpoint = cboOrder.SelectedValue is int orderId && orderId > 0
                    ? $"orderdetails?orderId={orderId}"
                    : "orderdetails";
                var details = await client.GetFromJsonAsync<List<OrderDetailDto>>(endpoint) ?? [];
                dgvDetails.DataSource = details;
                SetColumn(nameof(OrderDetailDto.OrderDetailId), "Mã chi tiết", 45);
                SetColumn(nameof(OrderDetailDto.OrderId), "Hóa đơn", 45);
                SetColumn(nameof(OrderDetailDto.ProductName), "Sản phẩm", 120);
                SetColumn(nameof(OrderDetailDto.Barcode), "Mã vạch", 75);
                SetColumn(nameof(OrderDetailDto.Quantity), "Số lượng", 50);
                SetColumn(nameof(OrderDetailDto.UnitPrice), "Đơn giá", 70);
                SetColumn(nameof(OrderDetailDto.Subtotal), "Thành tiền", 75);
                if (dgvDetails.Columns[nameof(OrderDetailDto.ProductId)] is { } productIdColumn)
                    productIdColumn.Visible = false;
            }
            catch (Exception ex) { ShowError("Không tải được chi tiết hóa đơn", ex); }
        }

        private void SetColumn(string name, string title, float weight)
        {
            if (dgvDetails.Columns[name] is { } column) { column.HeaderText = title; column.FillWeight = weight; }
        }

        private async void cboOrder_SelectedValueChanged(object? sender, EventArgs e)
        {
            if (_lookupsLoaded) await LoadDetailsAsync();
        }

        private void cboProduct_SelectedValueChanged(object? sender, EventArgs e) => UpdateProductPrice();

        private void UpdateProductPrice()
        {
            if (cboProduct.SelectedItem is ProductDto product)
                txtUnitPrice.Text = product.Price.ToString("N0");
        }

        private void dgvDetails_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDetails.Rows[e.RowIndex].DataBoundItem is not OrderDetailDto detail) return;
            txtDetailId.Text = detail.OrderDetailId.ToString();
            cboOrder.SelectedValue = detail.OrderId;
            cboProduct.SelectedValue = detail.ProductId;
            txtQuantity.Text = detail.Quantity.ToString();
            txtUnitPrice.Text = detail.UnitPrice.ToString("N0");
            txtSubtotal.Text = detail.Subtotal.ToString("N0");
        }

        private async void btnLoad_Click(object? sender, EventArgs e) => await LoadDetailsAsync();

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadQuantity(out int quantity) || cboOrder.SelectedValue is not int orderId || cboProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Hãy chọn hóa đơn, sản phẩm và số lượng hợp lệ.");
                return;
            }
            var request = new { OrderId = orderId, ProductId = productId, Quantity = quantity };
            await SendAsync(client => client.PostAsJsonAsync("orderdetails", request), "Thêm chi tiết hóa đơn thành công!");
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtDetailId.Text, out int detailId) || !TryReadQuantity(out int quantity) || cboProduct.SelectedValue is not int productId)
            {
                MessageBox.Show("Hãy chọn chi tiết hóa đơn, sản phẩm và số lượng hợp lệ.");
                return;
            }
            var request = new { ProductId = productId, Quantity = quantity };
            await SendAsync(client => client.PutAsJsonAsync($"orderdetails/{detailId}", request), "Cập nhật chi tiết hóa đơn thành công!");
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtDetailId.Text, out int detailId)) { MessageBox.Show("Hãy chọn chi tiết cần xóa."); return; }
            if (MessageBox.Show("Xóa dòng chi tiết này và hoàn lại số lượng vào kho?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await SendAsync(client => client.DeleteAsync($"orderdetails/{detailId}"), "Đã xóa chi tiết và cập nhật tồn kho.");
        }

        private bool TryReadQuantity(out int quantity)
        {
            if (int.TryParse(txtQuantity.Text, out quantity) && quantity > 0) return true;
            MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.");
            return false;
        }

        private async Task SendAsync(Func<HttpClient, Task<HttpResponseMessage>> send, string successMessage)
        {
            try
            {
                using var client = Client();
                using var response = await send(client);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Thao tác thất bại ({(int)response.StatusCode}).\n{await response.Content.ReadAsStringAsync()}", "Lỗi");
                    return;
                }
                MessageBox.Show(successMessage, "Thông báo");
                await LoadDetailsAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
        private void ClearInputs()
        {
            txtDetailId.Clear(); txtQuantity.Text = "1"; txtSubtotal.Clear(); UpdateProductPrice();
        }

        private static void ShowError(string title, Exception ex) => MessageBox.Show($"{title}: {ex.Message}", "Lỗi");
    }

    public class OrderDetailDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class OrderOption
    {
        public OrderOption(int orderId, string displayName) { OrderId = orderId; DisplayName = displayName; }
        public int OrderId { get; }
        public string DisplayName { get; }
    }
}
