namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView _grid = null!; private TextBox _txtId = null!, _txtBarcode = null!, _txtName = null!, _txtKeyword = null!;
        private NumericUpDown _nudPrice = null!, _nudStock = null!; private ComboBox _cboCategory = null!, _cboFilterCategory = null!;
        private Button _btnDelete = null!, _btnSearch = null!, _btnLoad = null!, _btnAdd = null!, _btnUpdate = null!, _btnClear = null!;
        private Label _lblId = null!, _lblBarcode = null!, _lblName = null!, _lblPrice = null!, _lblStock = null!, _lblCategory = null!;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            _grid = new DataGridView(); _txtId = new TextBox(); _txtBarcode = new TextBox(); _txtName = new TextBox(); _txtKeyword = new TextBox();
            _nudPrice = new NumericUpDown(); _nudStock = new NumericUpDown(); _cboCategory = new ComboBox(); _cboFilterCategory = new ComboBox();
            _btnDelete = new Button(); _btnSearch = new Button(); _btnLoad = new Button(); _btnAdd = new Button(); _btnUpdate = new Button(); _btnClear = new Button();
            _lblId = new Label(); _lblBarcode = new Label(); _lblName = new Label(); _lblPrice = new Label(); _lblStock = new Label(); _lblCategory = new Label();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit(); ((System.ComponentModel.ISupportInitialize)_nudPrice).BeginInit(); ((System.ComponentModel.ISupportInitialize)_nudStock).BeginInit(); SuspendLayout();
            _txtKeyword.Location = new Point(300, 14); _txtKeyword.Name = "_txtKeyword"; _txtKeyword.PlaceholderText = "Tìm theo tên hoặc mã vạch..."; _txtKeyword.Size = new Size(300, 27); _txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _cboFilterCategory.Location = new Point(610, 14); _cboFilterCategory.Size = new Size(170, 28); _cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList; _cboFilterCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right; _cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            _btnSearch.Name = "_btnSearch"; _btnSearch.Location = new Point(790, 12); _btnSearch.Size = new Size(100, 32); _btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right; _btnSearch.Text = "Tìm kiếm"; _btnSearch.Click += btnSearch_Click;
            _btnLoad.Name = "_btnLoad"; _btnLoad.Location = new Point(12, 438); _btnLoad.Size = new Size(88, 32); _btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Left; _btnLoad.Text = "Tải lại"; _btnLoad.Click += btnLoad_Click;
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; _grid.Location = new Point(300, 58); _grid.MultiSelect = false; _grid.ReadOnly = true; _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; _grid.Size = new Size(668, 495); _grid.CellClick += Grid_CellClick;
            _lblId.Text = "Mã sản phẩm"; _lblId.Location = new Point(12, 14); _lblId.AutoSize = true; _txtId.Location = new Point(12, 37); _txtId.Size = new Size(260, 27); _txtId.ReadOnly = true;
            _lblBarcode.Text = "Mã vạch"; _lblBarcode.Location = new Point(12, 75); _lblBarcode.AutoSize = true; _txtBarcode.Location = new Point(12, 98); _txtBarcode.Size = new Size(260, 27); _txtBarcode.PlaceholderText = "Nhập / quét mã vạch";
            _lblName.Text = "Tên sản phẩm"; _lblName.Location = new Point(12, 136); _lblName.AutoSize = true; _txtName.Location = new Point(12, 159); _txtName.Size = new Size(260, 27); _txtName.PlaceholderText = "Nhập tên sản phẩm";
            _lblPrice.Text = "Giá bán (₫)"; _lblPrice.Location = new Point(12, 197); _lblPrice.AutoSize = true; _nudPrice.Location = new Point(12, 220); _nudPrice.Size = new Size(260, 27); _nudPrice.Maximum = 999999999; _nudPrice.DecimalPlaces = 0; _nudPrice.ThousandsSeparator = true;
            _lblStock.Text = "Số lượng tồn kho"; _lblStock.Location = new Point(12, 258); _lblStock.AutoSize = true; _nudStock.Location = new Point(12, 281); _nudStock.Size = new Size(260, 27); _nudStock.Maximum = 10000000; _nudStock.Minimum = 0;
            _lblCategory.Text = "Danh mục"; _lblCategory.Location = new Point(12, 319); _lblCategory.AutoSize = true; _cboCategory.Location = new Point(12, 342); _cboCategory.Size = new Size(260, 28); _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _btnAdd.Name = "_btnAdd"; _btnAdd.Location = new Point(12, 395); _btnAdd.Size = new Size(78, 32); _btnAdd.Text = "Thêm"; _btnAdd.Click += btnAdd_Click;
            _btnUpdate.Name = "_btnUpdate"; _btnUpdate.Location = new Point(96, 395); _btnUpdate.Size = new Size(94, 32); _btnUpdate.Text = "Cập nhật"; _btnUpdate.Click += btnUpdate_Click;
            _btnDelete.Name = "_btnDelete"; _btnDelete.Location = new Point(198, 395); _btnDelete.Size = new Size(75, 32); _btnDelete.Text = "Xóa"; _btnDelete.Click += btnDelete_Click;
            
            AutoScaleDimensions = new SizeF(8, 20); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(980, 565); MinimumSize = new Size(950, 520);
            Controls.Add(_grid); Controls.Add(_lblId); Controls.Add(_txtId); Controls.Add(_lblBarcode); Controls.Add(_txtBarcode); Controls.Add(_lblName); Controls.Add(_txtName); Controls.Add(_lblPrice); Controls.Add(_nudPrice); Controls.Add(_lblStock); Controls.Add(_nudStock); Controls.Add(_lblCategory); Controls.Add(_cboCategory); Controls.Add(_btnDelete); Controls.Add(_btnUpdate); Controls.Add(_btnAdd);  Controls.Add(_btnLoad); Controls.Add(_btnSearch); Controls.Add(_cboFilterCategory); Controls.Add(_txtKeyword);
            Name = "FormProductManagement"; Text = "Quản lý Sản phẩm"; Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit(); ((System.ComponentModel.ISupportInitialize)_nudPrice).EndInit(); ((System.ComponentModel.ISupportInitialize)_nudStock).EndInit(); ResumeLayout(false); PerformLayout();
        }
    }
}
