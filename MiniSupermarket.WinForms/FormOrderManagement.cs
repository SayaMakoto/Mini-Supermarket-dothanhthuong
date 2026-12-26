using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        public FormOrderManagement()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
            if (SessionManager.CurrentRole == "Cashier")
            {
                foreach (var control in new Control[] { lblId, txtOrderId, lblDate, dtpOrderDate, lblUser, cboUser, lblCustomer, cboCustomer, lblTotal, txtTotal, btnAdd, btnUpdate, btnDelete, btnClear })
                    control.Visible = false;
                dgvOrders.Location = new Point(12, 58);
                dgvOrders.Size = new Size(ClientSize.Width - 24, ClientSize.Height - 70);
                dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            btnDelete.Enabled = SessionManager.CurrentRole == "Admin";
            if (SessionManager.CurrentRole == "Admin") await LoadLookupsAsync();
            await LoadOrdersAsync();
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
                var users = await client.GetFromJsonAsync<List<UserDto>>("users") ?? [];
                if (SessionManager.CurrentRole != "Admin")
                    users = users.Where(item => item.Username == SessionManager.CurrentUsername).ToList();
                cboUser.DataSource = users;
                cboUser.DisplayMember = nameof(UserDto.Username);
                cboUser.ValueMember = nameof(UserDto.UserId);
                if (!string.IsNullOrWhiteSpace(SessionManager.CurrentUsername))
                {
                    var currentUser = users.FirstOrDefault(item => item.Username == SessionManager.CurrentUsername);
                    if (currentUser != null) cboUser.SelectedValue = currentUser.UserId;
                }
                cboUser.Enabled = SessionManager.CurrentRole == "Admin";

                var customers = await client.GetFromJsonAsync<List<CategoryCustomerDto>>("customers") ?? [];
                var options = new List<CustomerOption> { new(null, "Khách lẻ") };
                options.AddRange(customers.Select(item => new CustomerOption(item.CustomerId, item.CustomerName)));
                cboCustomer.DataSource = options;
                cboCustomer.DisplayMember = nameof(CustomerOption.DisplayName);
                cboCustomer.ValueMember = nameof(CustomerOption.CustomerId);
                cboCustomer.SelectedIndex = 0;
            }
            catch (Exception ex) { ShowError("Không tải được danh sách nhân viên/khách hàng", ex); }
        }

        private async Task LoadOrdersAsync(string? keyword = null)
        {
            try
            {
                using var client = Client();
                string endpoint = string.IsNullOrWhiteSpace(keyword)
                    ? "orders"
                    : $"orders/search?keyword={Uri.EscapeDataString(keyword)}";
                var orders = await client.GetFromJsonAsync<List<OrderDto>>(endpoint) ?? [];
                dgvOrders.DataSource = orders;
                SetColumn(nameof(OrderDto.OrderId), "Mã hóa đơn", 50);
                SetColumn(nameof(OrderDto.OrderDate), "Ngày lập", 100);
                SetColumn(nameof(OrderDto.Username), "Nhân viên", 80);
                SetColumn(nameof(OrderDto.CustomerName), "Khách hàng", 100);
                SetColumn(nameof(OrderDto.TotalAmount), "Tổng tiền", 85);
                if (dgvOrders.Columns[nameof(OrderDto.OrderDate)] is { } dateColumn)
                    dateColumn.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (dgvOrders.Columns[nameof(OrderDto.CustomerId)] is { } customerIdColumn)
                    customerIdColumn.Visible = false;
                if (dgvOrders.Columns[nameof(OrderDto.UserId)] is { } userIdColumn)
                    userIdColumn.Visible = false;
            }
            catch (Exception ex) { ShowError("Không tải được danh sách hóa đơn", ex); }
        }

        private void SetColumn(string name, string title, float weight)
        {
            if (dgvOrders.Columns[name] is { } column) { column.HeaderText = title; column.FillWeight = weight; }
        }

        private void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvOrders.Rows[e.RowIndex].DataBoundItem is not OrderDto order) return;
            txtOrderId.Text = order.OrderId.ToString();
            dtpOrderDate.Value = order.OrderDate.ToLocalTime();
            if (cboUser.Items.Count > 0)
                cboUser.SelectedValue = order.UserId;

            if (cboCustomer.Items.Count > 0)
            {
                if (order.CustomerId.HasValue)
                    cboCustomer.SelectedValue = order.CustomerId.Value;
                else
                    cboCustomer.SelectedIndex = 0;
            }
            txtTotal.Text = order.TotalAmount.ToString("N0");
        }

        private async void btnLoad_Click(object? sender, EventArgs e) => await LoadOrdersAsync();
        private async void btnSearch_Click(object? sender, EventArgs e) => await LoadOrdersAsync(txtKeyword.Text.Trim());

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadInput(out var request)) return;
            await SendAsync(client => client.PostAsJsonAsync("orders", request), "Tạo hóa đơn thành công!");
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int id)) { MessageBox.Show("Hãy chọn hóa đơn cần sửa."); return; }
            if (!TryReadInput(out var request)) return;
            await SendAsync(client => client.PutAsJsonAsync($"orders/{id}", request), "Cập nhật hóa đơn thành công!");
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int id)) { MessageBox.Show("Hãy chọn hóa đơn cần xóa."); return; }
            if (MessageBox.Show($"Xóa hóa đơn ID {id}? Tồn kho sản phẩm trong hóa đơn sẽ được hoàn lại.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await SendAsync(client => client.DeleteAsync($"orders/{id}"), "Xóa hóa đơn thành công!");
        }

        private bool TryReadInput(out OrderWriteDto request)
        {
            request = new OrderWriteDto();
            if (cboUser.SelectedValue is not int userId)
            {
                MessageBox.Show("Không có nhân viên hợp lệ để lập hóa đơn.");
                return false;
            }
            request.UserId = userId;
            request.OrderDate = dtpOrderDate.Value;
            request.CustomerId = cboCustomer.SelectedItem is CustomerOption selected ? selected.CustomerId : null;
            return true;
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
                await LoadOrdersAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
        private void ClearInputs()
        {
            txtOrderId.Clear(); txtTotal.Text = "0"; dtpOrderDate.Value = DateTime.Now;
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            if (SessionManager.CurrentRole == "Admin" && cboUser.Items.Count > 0) cboUser.SelectedIndex = 0;
        }

        private static void ShowError(string title, Exception ex) => MessageBox.Show($"{title}: {ex.Message}", "Lỗi");
    }

    public class OrderDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
    }

    public class OrderWriteDto
    {
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public int? CustomerId { get; set; }
    }

    public class CategoryCustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
    }

    public class CustomerOption
    {
        public CustomerOption(int? customerId, string displayName) { CustomerId = customerId; DisplayName = displayName; }
        public int? CustomerId { get; }
        public string DisplayName { get; }
    }
}
