#nullable enable
namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView dgvUsers = null!;
        private TextBox txtId = null!;
        private TextBox txtUsername = null!;
        private TextBox txtFullName = null!;
        private TextBox txtPassword = null!;
        private TextBox txtKeyword = null!;
        private ComboBox cboRole = null!;
        private CheckBox chkActive = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Label lblId = null!;
        private Label lblUsername = null!;
        private Label lblFullName = null!;
        private Label lblPassword = null!;
        private Label lblRole = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            txtId = new TextBox(); txtUsername = new TextBox(); txtFullName = new TextBox();
            txtPassword = new TextBox(); txtKeyword = new TextBox(); cboRole = new ComboBox();
            chkActive = new CheckBox(); btnSearch = new Button(); btnLoad = new Button();
            btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button(); btnResetPassword = new Button(); btnToggleLock = new Button();
            lblId = new Label(); lblUsername = new Label(); lblFullName = new Label(); lblPassword = new Label(); lblRole = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(300, 14); txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tìm username hoặc họ tên"; txtKeyword.Size = new Size(420, 27);
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(718, 12); btnSearch.Name = "btnSearch"; btnSearch.Size = new Size(100, 32);
            btnSearch.Text = "Tìm kiếm"; btnSearch.Click += btnSearch_Click;
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(826, 12); btnLoad.Name = "btnLoad"; btnLoad.Size = new Size(88, 32);
            btnLoad.Text = "Tải lại"; btnLoad.Click += btnLoad_Click;

            lblId.AutoSize = true; lblId.Location = new Point(12, 58); lblId.Name = "lblId"; lblId.Text = "Mã tài khoản"; txtId.Location = new Point(12, 81); txtId.Name = "txtId"; txtId.ReadOnly = true; txtId.Size = new Size(250, 27);
            lblUsername.AutoSize = true; lblUsername.Location = new Point(12, 120); lblUsername.Name = "lblUsername"; lblUsername.Text = "Username"; txtUsername.Location = new Point(12, 143); txtUsername.Name = "txtUsername"; txtUsername.PlaceholderText = "Tối thiểu 3 ký tự"; txtUsername.Size = new Size(250, 27);
            lblFullName.AutoSize = true; lblFullName.Location = new Point(12, 182); lblFullName.Name = "lblFullName"; lblFullName.Text = "Họ và tên"; txtFullName.Location = new Point(12, 205); txtFullName.Name = "txtFullName"; txtFullName.Size = new Size(250, 27);
            lblPassword.AutoSize = true; lblPassword.Location = new Point(12, 244); lblPassword.Name = "lblPassword"; lblPassword.Text = "Mật khẩu"; txtPassword.Location = new Point(12, 267); txtPassword.Name = "txtPassword"; txtPassword.UseSystemPasswordChar = true; txtPassword.PlaceholderText = "Mật khẩu (tối thiểu 6 ký tự)"; txtPassword.Size = new Size(250, 27);
            lblRole.AutoSize = true; lblRole.Location = new Point(12, 306); lblRole.Name = "lblRole"; lblRole.Text = "Vai trò"; cboRole.DropDownStyle = ComboBoxStyle.DropDownList; cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" }); cboRole.Location = new Point(12, 329); cboRole.Name = "cboRole"; cboRole.Size = new Size(250, 28); cboRole.SelectedIndex = 1;
            chkActive.AutoSize = true; chkActive.Checked = true; chkActive.Location = new Point(12, 368); chkActive.Name = "chkActive"; chkActive.Text = "Tài khoản đang hoạt động";

            btnAdd.Location = new Point(12, 438); btnAdd.Name = "btnAdd"; btnAdd.Size = new Size(78, 32); btnAdd.Text = "Thêm"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(96, 438); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new Size(94, 32); btnUpdate.Text = "Cập nhật"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(198, 438); btnDelete.Name = "btnDelete"; btnDelete.Size = new Size(75, 32); btnDelete.Text = "Xóa"; btnDelete.Click += btnDelete_Click;
            btnResetPassword.Location = new Point(12, 478); btnResetPassword.Name = "btnResetPassword"; btnResetPassword.Size = new Size(128, 32); btnResetPassword.Text = "Đặt lại mật khẩu"; btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Location = new Point(146, 478); btnToggleLock.Name = "btnToggleLock"; btnToggleLock.Size = new Size(127, 32); btnToggleLock.Text = "Khóa / Mở khóa"; btnToggleLock.Click += btnToggleLock_Click;
            btnClear.Location = new Point(12, 518); btnClear.Name = "btnClear"; btnClear.Size = new Size(100, 32); btnClear.Text = "Xóa trắng"; btnClear.Click += btnClear_Click;

            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvUsers.Location = new Point(300, 58);
            dgvUsers.Name = "dgvUsers"; dgvUsers.ReadOnly = true; dgvUsers.AllowUserToAddRows = false; dgvUsers.MultiSelect = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvUsers.Size = new Size(668, 495); dgvUsers.CellClick += dgvUsers_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 565);
            Controls.Add(dgvUsers); Controls.Add(btnClear); Controls.Add(btnToggleLock); Controls.Add(btnResetPassword); Controls.Add(btnDelete); Controls.Add(btnUpdate); Controls.Add(btnAdd);
            Controls.Add(chkActive); Controls.Add(cboRole); Controls.Add(txtPassword); Controls.Add(txtFullName); Controls.Add(txtUsername); Controls.Add(txtId);
            Controls.Add(lblRole); Controls.Add(lblPassword); Controls.Add(lblFullName); Controls.Add(lblUsername); Controls.Add(lblId);
            Controls.Add(btnLoad); Controls.Add(btnSearch); Controls.Add(txtKeyword);
            MinimumSize = new Size(950, 520); Name = "FormUserManagement"; Text = "Quản lý Tài khoản"; Load += FormUserManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit(); ResumeLayout(false); PerformLayout();
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e) => await ResetPasswordAsync();
        private async void btnToggleLock_Click(object? sender, EventArgs e) => await ToggleLockAsync();
    }
}
