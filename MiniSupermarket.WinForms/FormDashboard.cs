namespace MiniSupermarket.WinForms
{
    public partial class FormDashboard : Form
    {
        private Form? _activeChildForm;

        public bool LogoutRequested { get; private set; }

        public FormDashboard()
        {
            InitializeComponent();
            lblAccount.Text = SessionManager.CurrentRole;
            Text = $"Mini Supermarket - {SessionManager.CurrentRole}";
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            ShowChildForm(new FormCategoryManagement());
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ShowChildForm(new FormCategoryManagement());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            ShowChildForm(new FormCustomerManagement());
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowChildForm(new FormProductManagement());
        }

        // Hiển thị form quản lý được chọn bên phải của sidebar
        private void ShowChildForm(Form childForm)
        {
            if (_activeChildForm != null)
            {
                contentPanel.Controls.Remove(_activeChildForm);
                _activeChildForm.Close();
                _activeChildForm.Dispose();
            }

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            LogoutRequested = true;
            SessionManager.Clear();
            Close();
        }
    }
}
