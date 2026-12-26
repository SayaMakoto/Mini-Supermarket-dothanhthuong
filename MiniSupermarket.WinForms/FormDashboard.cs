namespace MiniSupermarket.WinForms
{
    public partial class FormDashboard : Form
    {
        internal Form? _activeChildForm;
        public bool LogoutRequested { get; private set; }
        private readonly List<Button> _navigationButtons = [];

        public FormDashboard()
        {
            InitializeComponent();
            var role = SessionManager.CurrentRole;
            lblAccount.Text = $"{SessionManager.CurrentUsername} · {role}";
            lblHeaderUser.Text = $"{SessionManager.CurrentUsername}   |   {role}";
            Text = $"Nutri Mart | POS & Quản lý kho - {role}";
            lblHeaderUser.Text = $"NUTRI MART   ·   {SessionManager.CurrentUsername}  |  {role}";
            ConfigureRoleNavigation(role);
            _navigationButtons.AddRange([btnPOS, btnCategories, btnProducts, btnCustomers, btnReports, btnUsers, btnOrders, btnOrderDetails]);
        }

        private void ConfigureRoleNavigation(string role)
        {
            btnPOS.Visible = role is "Admin" or "Cashier";
            btnCategories.Visible = role is "Admin" or "Warehouse";
            btnProducts.Visible = role is "Admin" or "Warehouse" or "Cashier";
            btnCustomers.Visible = role is "Admin" or "Cashier";
            btnReports.Visible = role == "Admin";
            btnUsers.Visible = role == "Admin";
            btnOrders.Visible = role is "Admin" or "Cashier";
            btnOrderDetails.Visible = role is "Admin" or "Cashier";
        }

        private void FormDashboard_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole == "Cashier") btnPOS_Click(this, EventArgs.Empty);
            else if (SessionManager.CurrentRole == "Warehouse") btnProducts_Click(this, EventArgs.Empty);
            else btnCategories_Click(this, EventArgs.Empty);
        }

        private void btnPOS_Click(object? sender, EventArgs e) => ShowChildForm(new FormPOS(), "Bán hàng POS", btnPOS);
        private void btnCategories_Click(object? sender, EventArgs e) => ShowChildForm(new FormCategoryManagement(), "Quản lý Danh mục", btnCategories);
        private void btnCustomers_Click(object? sender, EventArgs e) => ShowChildForm(new FormCustomerManagement(), "Quản lý Khách hàng", btnCustomers);
        private void btnProducts_Click(object? sender, EventArgs e) => ShowChildForm(new FormProductManagement(), "Quản lý Sản phẩm", btnProducts);
        private void btnUsers_Click(object? sender, EventArgs e) => ShowChildForm(new FormUserManagement(), "Quản lý Tài khoản", btnUsers);
        private void btnOrders_Click(object? sender, EventArgs e) => ShowChildForm(new FormOrderManagement(), "Quản lý Hóa đơn", btnOrders);
        private void btnOrderDetails_Click(object? sender, EventArgs e) => ShowChildForm(new FormOrderDetailManagement(), "Chi tiết hóa đơn", btnOrderDetails);
        private void btnReports_Click(object? sender, EventArgs e) => ShowChildForm(new FormQuickReport(), "Báo cáo nhanh", btnReports);

        private void ShowChildForm(Form childForm, string title, Button activeButton)
        {
            if (_activeChildForm != null)
            {
                contentPanel.Controls.Remove(_activeChildForm);
                _activeChildForm.Close(); _activeChildForm.Dispose();
            }
            _activeChildForm = childForm;
            childForm.TopLevel = false; childForm.FormBorderStyle = FormBorderStyle.None; childForm.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(childForm); childForm.Show(); lblPageTitle.Text = title;
            foreach (var button in _navigationButtons)
                button.BackColor = button == activeButton ? Color.FromArgb(56, 121, 81) : Color.FromArgb(25, 61, 46);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;
            LogoutRequested = true; SessionManager.Clear(); Close();
        }
    }
}
