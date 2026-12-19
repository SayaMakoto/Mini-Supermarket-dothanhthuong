namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            txtBarcode = new TextBox(); btnAddBarcode = new Button(); txtCustomerSearch = new TextBox(); btnFindCustomer = new Button();
            lblCustomer = new Label(); gridCart = new DataGridView(); nudQuantity = new NumericUpDown(); btnAddSelected = new Button();
            lblTotal = new Label(); txtCashReceived = new TextBox(); lblChange = new Label(); btnCheckout = new Button(); btnCancel = new Button();
            gridProducts = new DataGridView(); lblBarcode = new Label(); lblCustomerSearch = new Label(); lblCash = new Label();
            ((System.ComponentModel.ISupportInitialize)gridCart).BeginInit(); ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridProducts).BeginInit(); SuspendLayout();
            lblBarcode.Text = "Quét / nhập mã vạch"; lblBarcode.Location = new Point(16, 14); lblBarcode.AutoSize = true;
            txtBarcode.Location = new Point(16, 39); txtBarcode.Size = new Size(290, 27); txtBarcode.PlaceholderText = "Quét mã vạch rồi nhấn Enter"; txtBarcode.KeyDown += txtBarcode_KeyDown;
            btnAddBarcode.Location = new Point(314, 38); btnAddBarcode.Size = new Size(105, 30); btnAddBarcode.Text = "Thêm mã vạch"; btnAddBarcode.Click += btnAddBarcode_Click;
            lblCustomerSearch.Text = "Tìm khách hàng theo tên / điện thoại"; lblCustomerSearch.Location = new Point(445, 14); lblCustomerSearch.AutoSize = true;
            txtCustomerSearch.Location = new Point(445, 39); txtCustomerSearch.Size = new Size(285, 27); txtCustomerSearch.PlaceholderText = "Bỏ trống nếu khách lẻ";
            btnFindCustomer.Location = new Point(738, 38); btnFindCustomer.Size = new Size(105, 30); btnFindCustomer.Text = "Tìm khách"; btnFindCustomer.Click += btnFindCustomer_Click;
            lblCustomer.Location = new Point(858, 39); lblCustomer.Size = new Size(350, 28); lblCustomer.Text = "Khách lẻ"; lblCustomer.TextAlign = ContentAlignment.MiddleLeft;
            gridCart.Location = new Point(16, 82); gridCart.Size = new Size(1192, 300); gridCart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridCart.ReadOnly = true; gridCart.AllowUserToAddRows = false; gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; gridCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProducts.Location = new Point(16, 398); gridProducts.Size = new Size(675, 228); gridProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gridProducts.ReadOnly = true; gridProducts.AllowUserToAddRows = false; gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; gridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            nudQuantity.Location = new Point(710, 422); nudQuantity.Minimum = 1; nudQuantity.Maximum = 100000; nudQuantity.Value = 1; nudQuantity.Size = new Size(95, 27);
            btnAddSelected.Location = new Point(818, 420); btnAddSelected.Size = new Size(150, 32); btnAddSelected.Text = "Thêm vào giỏ"; btnAddSelected.Click += btnAddSelected_Click;
            lblTotal.Location = new Point(710, 470); lblTotal.Size = new Size(480, 36); lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold); lblTotal.Text = "Tổng: 0 ₫";
            lblCash.Text = "Tiền khách đưa"; lblCash.Location = new Point(710, 519); lblCash.AutoSize = true;
            txtCashReceived.Location = new Point(710, 544); txtCashReceived.Size = new Size(220, 27); txtCashReceived.PlaceholderText = "Nhập số tiền"; txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            lblChange.Location = new Point(710, 579); lblChange.Size = new Size(470, 27); lblChange.Text = "Tiền thối: 0 ₫";
            btnCheckout.Location = new Point(978, 535); btnCheckout.Size = new Size(125, 42); btnCheckout.Text = "Thanh toán (F9)"; btnCheckout.Click += btnCheckout_Click;
            btnCancel.Location = new Point(1109, 535); btnCancel.Size = new Size(99, 42); btnCancel.Text = "Hủy giỏ"; btnCancel.Click += btnCancel_Click;
            AutoScaleDimensions = new SizeF(8, 20); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1224, 642); MinimumSize = new Size(1000, 600);
            Controls.Add(btnCancel); Controls.Add(btnCheckout); Controls.Add(lblChange); Controls.Add(txtCashReceived); Controls.Add(lblCash); Controls.Add(lblTotal); Controls.Add(btnAddSelected); Controls.Add(nudQuantity); Controls.Add(gridProducts); Controls.Add(gridCart); Controls.Add(lblCustomer); Controls.Add(btnFindCustomer); Controls.Add(txtCustomerSearch); Controls.Add(lblCustomerSearch); Controls.Add(btnAddBarcode); Controls.Add(txtBarcode); Controls.Add(lblBarcode);
            Name = "FormPOS"; Text = "Bán hàng POS"; KeyPreview = true; KeyDown += FormPOS_KeyDown; Load += FormPOS_Load;
            ((System.ComponentModel.ISupportInitialize)gridCart).EndInit(); ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit(); ((System.ComponentModel.ISupportInitialize)gridProducts).EndInit(); ResumeLayout(false); PerformLayout();
        }
        private TextBox txtBarcode = null!, txtCustomerSearch = null!, txtCashReceived = null!;
        private Button btnAddBarcode = null!, btnFindCustomer = null!, btnAddSelected = null!, btnCheckout = null!, btnCancel = null!;
        private Label lblCustomer = null!, lblTotal = null!, lblChange = null!, lblBarcode = null!, lblCustomerSearch = null!, lblCash = null!;
        private DataGridView gridCart = null!, gridProducts = null!; private NumericUpDown nudQuantity = null!;
    }
}
