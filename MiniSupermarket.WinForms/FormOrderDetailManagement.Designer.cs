namespace MiniSupermarket.WinForms
{
    partial class FormOrderDetailManagement
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView dgvDetails = null!;
        private TextBox txtDetailId = null!;
        private TextBox txtQuantity = null!;
        private TextBox txtUnitPrice = null!;
        private TextBox txtSubtotal = null!;
        private ComboBox cboOrder = null!;
        private ComboBox cboProduct = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Label lblId = null!;
        private Label lblOrder = null!;
        private Label lblProduct = null!;
        private Label lblQuantity = null!;
        private Label lblUnitPrice = null!;
        private Label lblSubtotal = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvDetails = new DataGridView(); txtDetailId = new TextBox(); txtQuantity = new TextBox(); txtUnitPrice = new TextBox(); txtSubtotal = new TextBox();
            cboOrder = new ComboBox(); cboProduct = new ComboBox(); btnLoad = new Button(); btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
            lblId = new Label(); lblOrder = new Label(); lblProduct = new Label(); lblQuantity = new Label(); lblUnitPrice = new Label(); lblSubtotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit(); SuspendLayout();

            lblId.AutoSize = true; lblId.Location = new Point(12, 58); lblId.Name = "lblId"; lblId.Text = "Mã chi tiết"; txtDetailId.Location = new Point(12, 81); txtDetailId.Name = "txtDetailId"; txtDetailId.ReadOnly = true; txtDetailId.Size = new Size(260, 27);
            lblOrder.AutoSize = true; lblOrder.Location = new Point(12, 120); lblOrder.Name = "lblOrder"; lblOrder.Text = "Hóa đơn"; cboOrder.DropDownStyle = ComboBoxStyle.DropDownList; cboOrder.Location = new Point(12, 143); cboOrder.Name = "cboOrder"; cboOrder.Size = new Size(260, 28); cboOrder.SelectedValueChanged += cboOrder_SelectedValueChanged;
            lblProduct.AutoSize = true; lblProduct.Location = new Point(12, 182); lblProduct.Name = "lblProduct"; lblProduct.Text = "Sản phẩm"; cboProduct.DropDownStyle = ComboBoxStyle.DropDownList; cboProduct.Location = new Point(12, 205); cboProduct.Name = "cboProduct"; cboProduct.Size = new Size(260, 28);
            lblQuantity.AutoSize = true; lblQuantity.Location = new Point(12, 244); lblQuantity.Name = "lblQuantity"; lblQuantity.Text = "Số lượng"; txtQuantity.Location = new Point(12, 267); txtQuantity.Name = "txtQuantity"; txtQuantity.Size = new Size(260, 27); txtQuantity.Text = "1";
            lblUnitPrice.AutoSize = true; lblUnitPrice.Location = new Point(12, 306); lblUnitPrice.Name = "lblUnitPrice"; lblUnitPrice.Text = "Đơn giá hiện tại"; txtUnitPrice.Location = new Point(12, 329); txtUnitPrice.Name = "txtUnitPrice"; txtUnitPrice.ReadOnly = true; txtUnitPrice.Size = new Size(260, 27);
            lblSubtotal.AutoSize = true; lblSubtotal.Location = new Point(12, 368); lblSubtotal.Name = "lblSubtotal"; lblSubtotal.Text = "Thành tiền"; txtSubtotal.Location = new Point(12, 391); txtSubtotal.Name = "txtSubtotal"; txtSubtotal.ReadOnly = true; txtSubtotal.Size = new Size(260, 27);

            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnLoad.Location = new Point(826, 12); btnLoad.Name = "btnLoad"; btnLoad.Size = new Size(88, 32); btnLoad.Text = "Tải lại"; btnLoad.Click += btnLoad_Click;
            btnAdd.Location = new Point(12, 438); btnAdd.Name = "btnAdd"; btnAdd.Size = new Size(78, 32); btnAdd.Text = "Thêm"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new Point(96, 438); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new Size(94, 32); btnUpdate.Text = "Cập nhật"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new Point(198, 438); btnDelete.Name = "btnDelete"; btnDelete.Size = new Size(75, 32); btnDelete.Text = "Xóa"; btnDelete.Click += btnDelete_Click;
            btnClear.Location = new Point(12, 478); btnClear.Name = "btnClear"; btnClear.Size = new Size(100, 32); btnClear.Text = "Xóa trắng"; btnClear.Click += btnClear_Click;

            dgvDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvDetails.Location = new Point(300, 58);
            dgvDetails.Name = "dgvDetails"; dgvDetails.ReadOnly = true; dgvDetails.AllowUserToAddRows = false; dgvDetails.AllowUserToDeleteRows = false; dgvDetails.MultiSelect = false; dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvDetails.Size = new Size(668, 495); dgvDetails.CellClick += dgvDetails_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 565);
            Controls.Add(dgvDetails); Controls.Add(btnClear); Controls.Add(btnDelete); Controls.Add(btnUpdate); Controls.Add(btnAdd); Controls.Add(btnLoad);
            Controls.Add(txtSubtotal); Controls.Add(lblSubtotal); Controls.Add(txtUnitPrice); Controls.Add(lblUnitPrice); Controls.Add(txtQuantity); Controls.Add(lblQuantity);
            Controls.Add(cboProduct); Controls.Add(lblProduct); Controls.Add(cboOrder); Controls.Add(lblOrder); Controls.Add(txtDetailId); Controls.Add(lblId);
            MinimumSize = new Size(950, 520); Name = "FormOrderDetailManagement"; Text = "Quản lý Chi tiết hóa đơn"; Load += FormOrderDetailManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit(); ResumeLayout(false); PerformLayout();
        }
    }
}
