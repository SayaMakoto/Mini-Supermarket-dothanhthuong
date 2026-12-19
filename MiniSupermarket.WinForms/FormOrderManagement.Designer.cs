namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView dgvOrders = null!;
        private TextBox txtOrderId = null!;
        private TextBox txtTotal = null!;
        private TextBox txtKeyword = null!;
        private DateTimePicker dtpOrderDate = null!;
        private ComboBox cboUser = null!;
        private ComboBox cboCustomer = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Label lblId = null!;
        private Label lblDate = null!;
        private Label lblUser = null!;
        private Label lblCustomer = null!;
        private Label lblTotal = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvOrders = new DataGridView(); txtOrderId = new TextBox(); txtTotal = new TextBox(); txtKeyword = new TextBox();
            dtpOrderDate = new DateTimePicker(); cboUser = new ComboBox(); cboCustomer = new ComboBox();
            btnSearch = new Button(); btnLoad = new Button(); btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
            lblId = new Label(); lblDate = new Label(); lblUser = new Label(); lblCustomer = new Label(); lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit(); SuspendLayout();

            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(300, 14); txtKeyword.Name = "txtKeyword"; txtKeyword.PlaceholderText = "Tìm mã hóa đơn / username"; txtKeyword.Size = new Size(410, 27);
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(718, 12); btnSearch.Name = "btnSearch"; btnSearch.Size = new Size(100, 32); btnSearch.Text = "Tìm kiếm"; btnSearch.Click += btnSearch_Click;
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(826, 12); btnLoad.Name = "btnLoad"; btnLoad.Size = new Size(88, 32); btnLoad.Text = "Tải lại"; btnLoad.Click += btnLoad_Click;

            lblId.AutoSize = true; lblId.Location = new Point(12, 58); lblId.Name = "lblId"; lblId.Text = "Mã hóa đơn"; txtOrderId.Location = new Point(12, 81); txtOrderId.Name = "txtOrderId"; txtOrderId.ReadOnly = true; txtOrderId.Size = new Size(260, 27);
            lblDate.AutoSize = true; lblDate.Location = new Point(12, 120); lblDate.Name = "lblDate"; lblDate.Text = "Ngày lập"; dtpOrderDate.Format = DateTimePickerFormat.Custom; dtpOrderDate.CustomFormat = "dd/MM/yyyy HH:mm"; dtpOrderDate.Location = new Point(12, 143); dtpOrderDate.Name = "dtpOrderDate"; dtpOrderDate.Size = new Size(260, 27);
            lblUser.AutoSize = true; lblUser.Location = new Point(12, 182); lblUser.Name = "lblUser"; lblUser.Text = "Nhân viên"; cboUser.DropDownStyle = ComboBoxStyle.DropDownList; cboUser.Location = new Point(12, 205); cboUser.Name = "cboUser"; cboUser.Size = new Size(260, 28);
            lblCustomer.AutoSize = true; lblCustomer.Location = new Point(12, 244); lblCustomer.Name = "lblCustomer"; lblCustomer.Text = "Khách hàng"; cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList; cboCustomer.Location = new Point(12, 267); cboCustomer.Name = "cboCustomer"; cboCustomer.Size = new Size(260, 28);
            lblTotal.AutoSize = true; lblTotal.Location = new Point(12, 306); lblTotal.Name = "lblTotal"; lblTotal.Text = "Tổng tiền (tự tính từ chi tiết)"; txtTotal.Location = new Point(12, 329); txtTotal.Name = "txtTotal"; txtTotal.ReadOnly = true; txtTotal.Size = new Size(260, 27); txtTotal.Text = "0";

            btnAdd.Location = new Point(12, 438); btnAdd.Name = "btnAdd"; btnAdd.Size = new Size(78, 32); btnAdd.Text = "Thêm"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(96, 438); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new Size(94, 32); btnUpdate.Text = "Cập nhật"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(198, 438); btnDelete.Name = "btnDelete"; btnDelete.Size = new Size(75, 32); btnDelete.Text = "Xóa"; btnDelete.Click += btnDelete_Click;
            btnClear.Location = new Point(12, 478); btnClear.Name = "btnClear"; btnClear.Size = new Size(100, 32); btnClear.Text = "Xóa trắng"; btnClear.Click += btnClear_Click;

            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvOrders.Location = new Point(300, 58);
            dgvOrders.Name = "dgvOrders"; dgvOrders.ReadOnly = true; dgvOrders.AllowUserToAddRows = false; dgvOrders.AllowUserToDeleteRows = false; dgvOrders.MultiSelect = false; dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvOrders.Size = new Size(668, 495); dgvOrders.CellClick += dgvOrders_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 565);
            Controls.Add(dgvOrders); Controls.Add(btnClear); Controls.Add(btnDelete); Controls.Add(btnUpdate); Controls.Add(btnAdd);
            Controls.Add(txtTotal); Controls.Add(lblTotal); Controls.Add(cboCustomer); Controls.Add(lblCustomer); Controls.Add(cboUser); Controls.Add(lblUser);
            Controls.Add(dtpOrderDate); Controls.Add(lblDate); Controls.Add(txtOrderId); Controls.Add(lblId); Controls.Add(btnLoad); Controls.Add(btnSearch); Controls.Add(txtKeyword);
            MinimumSize = new Size(950, 520); Name = "FormOrderManagement"; Text = "Quản lý Hóa đơn"; Load += FormOrderManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit(); ResumeLayout(false); PerformLayout();
        }
    }
}
