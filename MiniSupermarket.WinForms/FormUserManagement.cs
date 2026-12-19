using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            bool isAdmin = SessionManager.CurrentRole == "Admin";
            btnAdd.Enabled = btnUpdate.Enabled = btnDelete.Enabled = btnResetPassword.Enabled = btnToggleLock.Enabled = isAdmin;
            Text = $"Quản lý tài khoản - {SessionManager.CurrentRole}";
            await LoadUsersAsync();
        }

        private static HttpClient Client()
        {
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7077/api/") };
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        private async Task LoadUsersAsync(string? search = null)
        {
            try
            {
                using var client = Client();
                var endpoint = string.IsNullOrWhiteSpace(search) ? "users" : $"users/search?keyword={Uri.EscapeDataString(search)}";
                var users = await client.GetFromJsonAsync<List<UserDto>>(endpoint) ?? [];
                dgvUsers.DataSource = users;
                SetColumn(nameof(UserDto.UserId), "Mã", 40);
                SetColumn(nameof(UserDto.Username), "Tên đăng nhập", 80);
                SetColumn(nameof(UserDto.FullName), "Họ tên", 130);
                SetColumn(nameof(UserDto.Role), "Vai trò", 60);
                SetColumn(nameof(UserDto.IsActive), "Đang hoạt động", 70);
                SetColumn(nameof(UserDto.CreatedAt), "Ngày tạo", 100);
                if (dgvUsers.Columns[nameof(UserDto.CreatedAt)] is { } createdColumn)
                    createdColumn.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            catch (Exception ex) { ShowError("Không tải được tài khoản", ex); }
        }

        private void SetColumn(string name, string title, float weight)
        {
            if (dgvUsers.Columns[name] is { } column)
            {
                column.HeaderText = title;
                column.FillWeight = weight;
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsers.Rows[e.RowIndex].DataBoundItem is not UserDto user) return;
            txtId.Text = user.UserId.ToString();
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            cboRole.Text = user.Role;
            chkActive.Checked = user.IsActive;
            txtPassword.Clear();
            txtPassword.PlaceholderText = "Để trống nếu không đổi mật khẩu";
        }

        private async void btnLoad_Click(object? sender, EventArgs e) => await LoadUsersAsync();
        private async void btnSearch_Click(object? sender, EventArgs e) => await LoadUsersAsync(txtKeyword.Text.Trim());

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;
            var body = new
            {
                Username = txtUsername.Text.Trim(), FullName = txtFullName.Text.Trim(),
                Password = txtPassword.Text, Role = cboRole.Text, IsActive = chkActive.Checked
            };
            await SendAsync(client => client.PostAsJsonAsync("users", body), "Thêm tài khoản thành công!");
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn tài khoản cần cập nhật.");
                return;
            }
            if (!ValidateInput(false)) return;
            var body = new
            {
                Username = txtUsername.Text.Trim(), FullName = txtFullName.Text.Trim(),
                Password = txtPassword.Text, Role = cboRole.Text, IsActive = chkActive.Checked
            };
            await SendAsync(client => client.PutAsJsonAsync($"users/{id}", body), "Cập nhật tài khoản thành công!");
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Hãy chọn tài khoản cần xóa.");
                return;
            }
            if (MessageBox.Show($"Xóa tài khoản ID {id}?", "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await SendAsync(client => client.DeleteAsync($"users/{id}"), "Xóa tài khoản thành công!");
        }

        private async Task ResetPasswordAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { MessageBox.Show("Chọn tài khoản cần đặt lại mật khẩu."); return; }
            if (txtPassword.Text.Length < 6) { MessageBox.Show("Nhập mật khẩu mới có ít nhất 6 ký tự."); return; }
            if (!ValidateInput(false)) return;
            var body = new { Username = txtUsername.Text.Trim(), FullName = txtFullName.Text.Trim(), Password = txtPassword.Text, Role = cboRole.Text, IsActive = chkActive.Checked };
            await SendAsync(client => client.PutAsJsonAsync($"users/{id}", body), "Đặt lại mật khẩu thành công!");
        }

        private async Task ToggleLockAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { MessageBox.Show("Chọn tài khoản cần khóa hoặc mở khóa."); return; }
            if (string.Equals(txtUsername.Text.Trim(), SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            { MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập."); return; }
            if (!ValidateInput(false)) return;
            chkActive.Checked = !chkActive.Checked;
            var body = new { Username = txtUsername.Text.Trim(), FullName = txtFullName.Text.Trim(), Password = "", Role = cboRole.Text, IsActive = chkActive.Checked };
            await SendAsync(client => client.PutAsJsonAsync($"users/{id}", body), chkActive.Checked ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.");
        }

        private bool ValidateInput(bool requirePassword)
        {
            if (txtUsername.Text.Trim().Length < 3 || txtFullName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Username tối thiểu 3 ký tự và họ tên tối thiểu 2 ký tự.");
                return false;
            }
            if ((requirePassword && txtPassword.Text.Length < 6) ||
                (!requirePassword && txtPassword.Text.Length is > 0 and < 6))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.");
                return false;
            }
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
                    var detail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Thao tác thất bại ({(int)response.StatusCode}).\n{detail}", "Lỗi");
                    return;
                }
                MessageBox.Show(successMessage, "Thông báo");
                await LoadUsersAsync();
                ClearInputs();
            }
            catch (Exception ex) { ShowError("Không thể gọi API", ex); }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();
        private void ClearInputs()
        {
            txtId.Clear(); txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear();
            txtPassword.PlaceholderText = "Mật khẩu (tối thiểu 6 ký tự)";
            cboRole.SelectedIndex = 1; chkActive.Checked = true;
        }

        private static void ShowError(string title, Exception ex) => MessageBox.Show($"{title}: {ex.Message}", "Lỗi");
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
