namespace MiniSupermarket.WinForms
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _activeChildForm?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            sidebarPanel = new Panel();
            lblBrand = new Label();
            btnCategories = new Button();
            btnCustomers = new Button();
            btnProducts = new Button();
            accountPanel = new Panel();
            lblAccountCaption = new Label();
            lblAccount = new Label();
            btnLogout = new Button();
            contentPanel = new Panel();
            sidebarPanel.SuspendLayout();
            accountPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.Controls.Add(btnCustomers);
            sidebarPanel.Controls.Add(btnProducts);
            sidebarPanel.Controls.Add(btnCategories);
            sidebarPanel.Controls.Add(lblBrand);
            sidebarPanel.Controls.Add(accountPanel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(235, 620);
            sidebarPanel.TabIndex = 0;
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Location = new Point(0, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Padding = new Padding(12, 12, 0, 0);
            lblBrand.Size = new Size(220, 60);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "MINI MARKET";
            // 
            // btnCategories
            // 
            btnCategories.Dock = DockStyle.Top;
            btnCategories.Location = new Point(0, 60);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(220, 42);
            btnCategories.TabIndex = 1;
            btnCategories.Text = "Quản lý Danh mục";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Dock = DockStyle.Top;
            btnCustomers.Location = new Point(0, 102);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(220, 42);
            btnCustomers.TabIndex = 2;
            btnCustomers.Text = "Quản lý Khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnProducts
            // 
            btnProducts.Dock = DockStyle.Top;
            btnProducts.Location = new Point(0, 144);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(220, 42);
            btnProducts.TabIndex = 3;
            btnProducts.Text = "Quản lý Sản phẩm";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // accountPanel
            // 
            accountPanel.Controls.Add(btnLogout);
            accountPanel.Controls.Add(lblAccount);
            accountPanel.Controls.Add(lblAccountCaption);
            accountPanel.Dock = DockStyle.Bottom;
            accountPanel.Location = new Point(0, 504);
            accountPanel.Name = "accountPanel";
            accountPanel.Padding = new Padding(12, 8, 12, 10);
            accountPanel.Size = new Size(220, 110);
            accountPanel.TabIndex = 3;
            // 
            // lblAccountCaption
            // 
            lblAccountCaption.AutoSize = true;
            lblAccountCaption.Location = new Point(12, 8);
            lblAccountCaption.Name = "lblAccountCaption";
            lblAccountCaption.Size = new Size(90, 20);
            lblAccountCaption.TabIndex = 0;
            lblAccountCaption.Text = "Đang đăng nhập";
            // 
            // lblAccount
            // 
            lblAccount.AutoEllipsis = true;
            lblAccount.Location = new Point(12, 31);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(196, 23);
            lblAccount.TabIndex = 1;
            lblAccount.Text = "Admin / Cashier";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(12, 63);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(196, 30);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // contentPanel
            // 
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 0);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(8);
            contentPanel.Size = new Size(980, 620);
            contentPanel.TabIndex = 1;
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 620);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            MinimumSize = new Size(1000, 600);
            Name = "FormDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Supermarket Dashboard";
            Load += FormDashboard_Load;
            sidebarPanel.ResumeLayout(false);
            accountPanel.ResumeLayout(false);
            accountPanel.PerformLayout();
            ResumeLayout(false);
        }

        private Panel sidebarPanel;
        private Label lblBrand;
        private Button btnCategories;
        private Button btnCustomers;
        private Button btnProducts;
        private Panel accountPanel;
        private Label lblAccountCaption;
        private Label lblAccount;
        private Button btnLogout;
        private Panel contentPanel;
    }
}
