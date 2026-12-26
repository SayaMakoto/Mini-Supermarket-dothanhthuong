using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Tạo HttpClient gửi kèm JWT để gọi các API khách hàng được bảo vệ
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7077/api/")
            };

            // Đính kèm Token vào Header theo chuẩn Bearer Authentication
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        public FormCustomerManagement()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }


        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dataGridView1.DataSource = customers;
                ConfigureCustomerGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dataGridView1.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells[nameof(CustomerDto.CustomerId)].Value?.ToString() ?? string.Empty;
            txtCustomerName.Text = row.Cells[nameof(CustomerDto.CustomerName)].Value?.ToString() ?? string.Empty;
            txtPhoneNumber.Text = row.Cells[nameof(CustomerDto.PhoneNumber)].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells[nameof(CustomerDto.Address)].Value?.ToString() ?? string.Empty;
            txtRewardPoints.Text = row.Cells[nameof(CustomerDto.RewardPoints)].Value?.ToString() ?? "0";
            cboMembershipRank.Text = row.Cells[nameof(CustomerDto.MembershipRank)].Value?.ToString() ?? "Chuẩn";
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetRewardPoints(out int points))
                return;

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = GetSelectedRank()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thất bại. Hãy kiểm tra thông tin và số điện thoại có bị trùng không.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowRequestError(ex);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryGetRewardPoints(out int points))
                return;

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = GetSelectedRank()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thất bại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowRequestError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"customers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thất bại.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xóa khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                ShowRequestError(ex);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                string escapedKeyword = Uri.EscapeDataString(keyword);
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={escapedKeyword}");
                dataGridView1.DataSource = result;
                ConfigureCustomerGrid();
            }
            catch (Exception ex)
            {
                ShowRequestError(ex);
            }
        }

        private bool TryGetRewardPoints(out int points)
        {
            if (int.TryParse(txtRewardPoints.Text, out points) && points >= 0)
                return true;

            MessageBox.Show("Điểm thưởng phải là số nguyên không âm.", "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ConfigureCustomerGrid()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridView1.RowTemplate.Height = 30;
            SetColumn("CustomerId", "Mã", 7);
            SetColumn("CustomerName", "Tên khách hàng", 15);
            SetColumn("PhoneNumber", "Số điện thoại", 13);
            SetColumn("Address", "Địa chỉ", 45);
            SetColumn("RewardPoints", "Điểm", 10);
            SetColumn("MembershipRank", "Hạng", 12);
        }

        private void SetColumn(string name, string headerText, float fillWeight)
        {
            if (!dataGridView1.Columns.Contains(name))
                return;

            var column = dataGridView1.Columns[name];
            column.HeaderText = headerText;
            column.FillWeight = fillWeight;
            column.MinimumWidth = name switch
            {
                "CustomerId" => 65,
                "CustomerName" => 145,
                "PhoneNumber" => 115,
                "Address" => 250,
                "RewardPoints" => 75,
                "MembershipRank" => 90,
                _ => 60
            };
        }

        private string GetSelectedRank() =>
            string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text;

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            if (cboMembershipRank.Items.Count > 0)
                cboMembershipRank.SelectedIndex = 0;
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();

        private static void ShowRequestError(Exception ex)
        {
            MessageBox.Show("Không thể kết nối tới API: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
