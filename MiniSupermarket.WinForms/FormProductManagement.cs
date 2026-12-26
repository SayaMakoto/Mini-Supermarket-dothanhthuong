using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        public FormProductManagement()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
            Text = $"Quản lý Sản phẩm - Quyền hiện tại: {SessionManager.CurrentRole}";
            _nudStock.Value = 0;
            if (SessionManager.CurrentRole == "Cashier")
            {
                foreach (var control in new Control[] { _lblId, _txtId, _lblBarcode, _txtBarcode, _lblName, _txtName, _lblPrice, _nudPrice, _lblStock, _nudStock, _lblCategory, _cboCategory, _btnAdd, _btnUpdate, _btnDelete, _btnClear })
                    control.Visible = false;
                _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                _grid.Location = new Point(12, 58);
                _grid.Size = new Size(ClientSize.Width - 24, ClientSize.Height - 70);
            }
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            bool canManage = SessionManager.CurrentRole is "Admin" or "Warehouse";
            _btnDelete.Enabled = SessionManager.CurrentRole == "Admin";
            _btnAdd.Enabled = _btnUpdate.Enabled = canManage;
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async void btnSearch_Click(object? sender, EventArgs e) => await SearchProductsAsync();
        private async void btnLoad_Click(object? sender, EventArgs e) => await LoadProductsAsync();
        private async void btnAdd_Click(object? sender, EventArgs e) => await CreateProductAsync();
        private async void btnUpdate_Click(object? sender, EventArgs e) => await UpdateProductAsync();
        private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteProductAsync();
        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.Rows[e.RowIndex].DataBoundItem is not ProductDto product)
                return;

            _txtId.Text = product.ProductId.ToString();
            _txtBarcode.Text = product.Barcode;
            _txtName.Text = product.ProductName;
            _nudPrice.Value = Math.Min(_nudPrice.Maximum, product.Price);
            _nudStock.Value = Math.Min(_nudStock.Maximum, product.StockQuantity);
            _cboCategory.SelectedValue = product.CategoryId;
        }

        private static HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7077/api/") };
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];
                _cboCategory.DataSource = categories.ToList();
                _cboCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                _cboCategory.ValueMember = nameof(CategoryDto.CategoryId);
                var filters = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "Tất cả danh mục" } };
                filters.AddRange(categories);
                _cboFilterCategory.DataSource = filters;
                _cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                _cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);
                if (_cboCategory.Items.Count > 0)
                    _cboCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh mục sản phẩm", ex);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var products = await client.GetFromJsonAsync<List<ProductDto>>("products") ?? [];
                products = ApplyCategoryFilter(products);
                _grid.DataSource = products;
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                ShowError("Không tải được danh sách sản phẩm", ex);
            }
        }

        private async Task SearchProductsAsync()
        {
            var keyword = _txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var products = await client.GetFromJsonAsync<List<ProductDto>>(
                    $"products/search?keyword={Uri.EscapeDataString(keyword)}") ?? [];
                products = ApplyCategoryFilter(products);
                _grid.DataSource = products;
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                ShowError("Tìm kiếm sản phẩm thất bại", ex);
            }
        }

        private async void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (IsHandleCreated && _cboFilterCategory.SelectedValue is int) await SearchProductsAsync();
        }

        private List<ProductDto> ApplyCategoryFilter(List<ProductDto> products)
        {
            return _cboFilterCategory.SelectedValue is int categoryId && categoryId > 0
                ? products.Where(product => product.CategoryId == categoryId).ToList()
                : products;
        }

        private async Task CreateProductAsync()
        {
            if (!TryReadForm(out var product))
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                using var response = await client.PostAsJsonAsync("products", product);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowResponseErrorAsync("Thêm sản phẩm thất bại", response);
                    return;
                }

                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo");
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private async Task UpdateProductAsync()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn sản phẩm cần cập nhật.", "Thông báo");
                return;
            }
            if (!TryReadForm(out var product))
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                using var response = await client.PutAsJsonAsync($"products/{id}", product);
                if (!response.IsSuccessStatusCode)
                {
                    await ShowResponseErrorAsync("Cập nhật sản phẩm thất bại", response);
                    return;
                }

                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo");
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private async Task DeleteProductAsync()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn sản phẩm cần xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm ID = {id}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                using var response = await client.DeleteAsync($"products/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    await ShowResponseErrorAsync("Xóa sản phẩm thất bại", response);
                    return;
                }

                MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo");
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private bool TryReadForm(out ProductDto product)
        {
            product = new ProductDto();
            if (string.IsNullOrWhiteSpace(_txtBarcode.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống.", "Dữ liệu chưa hợp lệ");
                return false;
            }
            var price = _nudPrice.Value;
            if (price <= 0)
            {
                MessageBox.Show("Giá bán phải là số lớn hơn 0.", "Dữ liệu chưa hợp lệ");
                return false;
            }
            var stock = (int)_nudStock.Value;
            if (_cboCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Vui lòng chọn danh mục sản phẩm.", "Dữ liệu chưa hợp lệ");
                return false;
            }

            product = new ProductDto
            {
                Barcode = _txtBarcode.Text.Trim(),
                ProductName = _txtName.Text.Trim(),
                Price = price,
                StockQuantity = stock,
                CategoryId = categoryId
            };
            return true;
        }

        private void ConfigureGrid()
        {
            SetColumn(nameof(ProductDto.ProductId), "Mã", 45);
            SetColumn(nameof(ProductDto.Barcode), "Mã vạch", 85);
            SetColumn(nameof(ProductDto.ProductName), "Tên sản phẩm", 150);
            SetColumn(nameof(ProductDto.Price), "Giá bán", 70);
            SetColumn(nameof(ProductDto.StockQuantity), "Tồn kho", 55);
            SetColumn(nameof(ProductDto.CategoryName), "Danh mục", 90);
            if (_grid.Columns[nameof(ProductDto.CategoryId)] is { } categoryIdColumn)
                categoryIdColumn.Visible = false;
        }

        private void SetColumn(string name, string title, float fillWeight)
        {
            if (!_grid.Columns.Contains(name)) return;
            if (_grid.Columns[name] is not { } column) return;
            column.HeaderText = title;
            column.FillWeight = fillWeight;
        }

        private void ClearInputs()
        {
            _txtId.Clear();
            _txtBarcode.Clear();
            _txtName.Clear();
            _nudPrice.Value = 0;
            _nudStock.Value = 0;
            if (_cboCategory.Items.Count > 0) _cboCategory.SelectedIndex = 0;
        }

        private static async Task ShowResponseErrorAsync(string title, HttpResponseMessage response)
        {
            var details = await response.Content.ReadAsStringAsync();
            MessageBox.Show($"{title} ({(int)response.StatusCode}).\n{details}", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowError(string title, Exception ex) =>
            MessageBox.Show($"{title}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
