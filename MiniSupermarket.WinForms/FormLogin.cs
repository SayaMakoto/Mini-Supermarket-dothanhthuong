namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            ManagementFormStyle.Apply(this);
            Text = "Nutri Mart | POS & Quản lý kho";
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                // Gọi endpoint POST /api/auth/login thông qua ApiClientService
                if (await ApiClientService.LoginAsync(username, password))
                {
                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở Dashboard và ẩn Form đăng nhập đi
                    using var dashboard = new FormDashboard();
                    Hide();
                    dashboard.ShowDialog();

                    if (dashboard.LogoutRequested)
                    {
                        // Đưa người dùng về màn hình đăng nhập sau khi đăng xuất
                        SessionManager.Clear();
                        txtUser.Clear();
                        txtPass.Clear();
                        Show();
                    }
                    else
                    {
                        Close(); // Đóng ứng dụng khi Dashboard được đóng
                    }
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
