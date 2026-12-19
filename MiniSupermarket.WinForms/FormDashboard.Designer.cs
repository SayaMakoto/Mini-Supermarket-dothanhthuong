namespace MiniSupermarket.WinForms
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null!;
        protected override void Dispose(bool disposing)
        {
            if (disposing) { _activeChildForm?.Dispose(); components?.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            sidebarPanel = new Panel();
            lblBrand = new Label();
            btnPOS = MakeNavButton("🛒  Bán hàng (POS)", btnPOS_Click);
            btnCategories = MakeNavButton("📁  Quản lý Danh mục", btnCategories_Click);
            btnProducts = MakeNavButton("📦  Quản lý Sản phẩm", btnProducts_Click);
            btnCustomers = MakeNavButton("👥  Quản lý Khách hàng", btnCustomers_Click);
            btnReports = MakeNavButton("📊  Báo cáo Doanh thu", btnReports_Click);
            btnUsers = MakeNavButton("🛡  Quản trị Tài khoản", btnUsers_Click);
            btnOrders = MakeNavButton("🧾  Quản lý Hóa đơn", btnOrders_Click);
            btnOrderDetails = MakeNavButton("📋  Chi tiết hóa đơn", btnOrderDetails_Click);
            accountPanel = new Panel();
            lblAccountCaption = new Label(); lblAccount = new Label();
            btnLogout = new Button(); topPanel = new Panel(); lblPageTitle = new Label();
            lblHeaderUser = new Label(); contentPanel = new Panel();
            sidebarPanel.SuspendLayout(); accountPanel.SuspendLayout(); topPanel.SuspendLayout(); SuspendLayout();

            sidebarPanel.BackColor = Color.FromArgb(25, 61, 46); sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Name = "sidebarPanel"; sidebarPanel.Size = new Size(230, 700); sidebarPanel.Padding = new Padding(10);
            lblBrand.Dock = DockStyle.Top; lblBrand.Height = 62; lblBrand.Text = "🌿  NUTRI MART";
            lblBrand.Font = new Font("Segoe UI", 15, FontStyle.Bold); lblBrand.ForeColor = Color.White;
            lblBrand.TextAlign = ContentAlignment.MiddleLeft; lblBrand.Padding = new Padding(8, 0, 0, 0);
            sidebarPanel.Controls.Add(btnOrderDetails); sidebarPanel.Controls.Add(btnOrders); sidebarPanel.Controls.Add(btnUsers);
            sidebarPanel.Controls.Add(btnReports); sidebarPanel.Controls.Add(btnCustomers); sidebarPanel.Controls.Add(btnProducts);
            sidebarPanel.Controls.Add(btnCategories); sidebarPanel.Controls.Add(btnPOS); sidebarPanel.Controls.Add(lblBrand);
            accountPanel.Dock = DockStyle.Bottom; accountPanel.Height = 104; accountPanel.Padding = new Padding(8);
            accountPanel.BackColor = Color.FromArgb(20, 49, 37);
            lblAccountCaption.Text = "ĐANG ĐĂNG NHẬP"; lblAccountCaption.ForeColor = Color.FromArgb(185, 207, 195);
            lblAccountCaption.Font = new Font("Segoe UI", 8, FontStyle.Bold); lblAccountCaption.Location = new Point(8, 7); lblAccountCaption.AutoSize = true;
            lblAccount.Text = ""; lblAccount.ForeColor = Color.White; lblAccount.Location = new Point(8, 28); lblAccount.Size = new Size(190, 24); lblAccount.AutoEllipsis = true;
            btnLogout.Text = "Đăng xuất"; btnLogout.Location = new Point(8, 58); btnLogout.Size = new Size(190, 32);
            btnLogout.FlatStyle = FlatStyle.Flat; btnLogout.FlatAppearance.BorderColor = Color.FromArgb(185, 207, 195);
            btnLogout.ForeColor = Color.White; btnLogout.BackColor = Color.FromArgb(42, 73, 61); btnLogout.Click += btnLogout_Click;
            accountPanel.Controls.Add(btnLogout); accountPanel.Controls.Add(lblAccount); accountPanel.Controls.Add(lblAccountCaption);
            sidebarPanel.Controls.Add(accountPanel);

            topPanel.Dock = DockStyle.Top; topPanel.Height = 62; topPanel.BackColor = Color.White; topPanel.Padding = new Padding(22, 0, 22, 0);
            lblPageTitle.Dock = DockStyle.Left; lblPageTitle.Width = 500; lblPageTitle.Text = "Tổng quan";
            lblPageTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold); lblPageTitle.ForeColor = Color.FromArgb(34, 53, 45);
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblHeaderUser.Dock = DockStyle.Right; lblHeaderUser.Width = 280; lblHeaderUser.TextAlign = ContentAlignment.MiddleRight;
            lblHeaderUser.ForeColor = Color.FromArgb(75, 95, 85); lblHeaderUser.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            topPanel.Controls.Add(lblHeaderUser); topPanel.Controls.Add(lblPageTitle);
            contentPanel.Dock = DockStyle.Fill; contentPanel.Padding = new Padding(14); contentPanel.BackColor = Color.FromArgb(244, 247, 241);
            contentPanel.Name = "contentPanel";
            AutoScaleDimensions = new SizeF(8, 20); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1280, 720);
            Controls.Add(contentPanel); Controls.Add(topPanel); Controls.Add(sidebarPanel); MinimumSize = new Size(1050, 620);
            Name = "FormDashboard"; StartPosition = FormStartPosition.CenterScreen; Text = "Nutri Mart POS"; Load += FormDashboard_Load;
            sidebarPanel.ResumeLayout(false); accountPanel.ResumeLayout(false); accountPanel.PerformLayout(); topPanel.ResumeLayout(false); ResumeLayout(false);
        }

        private static Button MakeNavButton(string text, EventHandler click)
        {
            var button = new Button { Text = text, Dock = DockStyle.Top, Height = 48, Margin = new Padding(0, 3, 0, 3), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, BackColor = Color.FromArgb(31, 58, 48), TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0), Font = new Font("Segoe UI", 9, FontStyle.Regular), UseVisualStyleBackColor = false };
            button.FlatAppearance.BorderSize = 0; button.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 91, 74); button.Click += click;
            return button;
        }

        private Panel sidebarPanel = null!, accountPanel = null!, topPanel = null!, contentPanel = null!;
        private Label lblBrand = null!, lblAccountCaption = null!, lblAccount = null!, lblPageTitle = null!, lblHeaderUser = null!;
        private Button btnPOS = null!, btnCategories = null!, btnProducts = null!, btnCustomers = null!, btnReports = null!, btnUsers = null!, btnOrders = null!, btnOrderDetails = null!, btnLogout = null!;
    }
}
