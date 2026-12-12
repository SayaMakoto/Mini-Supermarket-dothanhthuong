namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView _grid = null!;
        private TextBox _txtId = null!;
        private TextBox _txtBarcode = null!;
        private TextBox _txtName = null!;
        private TextBox _txtPrice = null!;
        private TextBox _txtStock = null!;
        private TextBox _txtKeyword = null!;
        private ComboBox _cboCategory = null!;
        private Button _btnDelete = null!;
        private Button _btnSearch = null!;
        private Button _btnLoad = null!;
        private Button _btnAdd = null!;
        private Button _btnUpdate = null!;
        private Button _btnClear = null!;
        private Label _lblId = null!;
        private Label _lblBarcode = null!;
        private Label _lblName = null!;
        private Label _lblPrice = null!;
        private Label _lblStock = null!;
        private Label _lblCategory = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            _grid = new DataGridView();
            _txtId = new TextBox();
            _txtBarcode = new TextBox();
            _txtName = new TextBox();
            _txtPrice = new TextBox();
            _txtStock = new TextBox();
            _txtKeyword = new TextBox();
            _cboCategory = new ComboBox();
            _btnDelete = new Button();
            _btnSearch = new Button();
            _btnLoad = new Button();
            _btnAdd = new Button();
            _btnUpdate = new Button();
            _btnClear = new Button();
            _lblId = new Label();
            _lblBarcode = new Label();
            _lblName = new Label();
            _lblPrice = new Label();
            _lblStock = new Label();
            _lblCategory = new Label();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // Search controls
            // 
            _txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _txtKeyword.Location = new Point(280, 16);
            _txtKeyword.Name = "_txtKeyword";
            _txtKeyword.PlaceholderText = "Tìm theo tên hoặc mã vạch...";
            _txtKeyword.Size = new Size(480, 27);
            _btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnSearch.Location = new Point(770, 14);
            _btnSearch.Name = "_btnSearch";
            _btnSearch.Size = new Size(100, 30);
            _btnSearch.Text = "Tìm kiếm";
            _btnSearch.UseVisualStyleBackColor = true;
            _btnSearch.Click += btnSearch_Click;
            _btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnLoad.Location = new Point(878, 14);
            _btnLoad.Name = "_btnLoad";
            _btnLoad.Size = new Size(86, 30);
            _btnLoad.Text = "Tải lại";
            _btnLoad.UseVisualStyleBackColor = true;
            _btnLoad.Click += btnLoad_Click;
            // 
            // Input fields
            // 
            _lblId.AutoSize = true;
            _lblId.Location = new Point(12, 60);
            _lblId.Name = "_lblId";
            _lblId.Size = new Size(96, 20);
            _lblId.Text = "Mã sản phẩm";
            _txtId.Location = new Point(12, 83);
            _txtId.Name = "_txtId";
            _txtId.Size = new Size(250, 27);
            _txtId.ReadOnly = true;
            _lblBarcode.AutoSize = true;
            _lblBarcode.Location = new Point(12, 130);
            _lblBarcode.Name = "_lblBarcode";
            _lblBarcode.Size = new Size(57, 20);
            _lblBarcode.Text = "Mã vạch";
            _txtBarcode.Location = new Point(12, 153);
            _txtBarcode.Name = "_txtBarcode";
            _txtBarcode.Size = new Size(250, 27);
            _txtBarcode.PlaceholderText = "Nhập mã vạch";
            _lblName.AutoSize = true;
            _lblName.Location = new Point(12, 200);
            _lblName.Name = "_lblName";
            _lblName.Size = new Size(96, 20);
            _lblName.Text = "Tên sản phẩm";
            _txtName.Location = new Point(12, 223);
            _txtName.Name = "_txtName";
            _txtName.Size = new Size(250, 27);
            _txtName.PlaceholderText = "Nhập tên sản phẩm";
            _lblPrice.AutoSize = true;
            _lblPrice.Location = new Point(12, 270);
            _lblPrice.Name = "_lblPrice";
            _lblPrice.Size = new Size(55, 20);
            _lblPrice.Text = "Giá bán";
            _txtPrice.Location = new Point(12, 293);
            _txtPrice.Name = "_txtPrice";
            _txtPrice.Size = new Size(250, 27);
            _txtPrice.PlaceholderText = "Nhập giá bán";
            _lblStock.AutoSize = true;
            _lblStock.Location = new Point(12, 340);
            _lblStock.Name = "_lblStock";
            _lblStock.Size = new Size(119, 20);
            _lblStock.Text = "Số lượng tồn kho";
            _txtStock.Location = new Point(12, 363);
            _txtStock.Name = "_txtStock";
            _txtStock.Size = new Size(250, 27);
            _txtStock.PlaceholderText = "Nhập số lượng tồn kho";
            _lblCategory.AutoSize = true;
            _lblCategory.Location = new Point(12, 410);
            _lblCategory.Name = "_lblCategory";
            _lblCategory.Size = new Size(65, 20);
            _lblCategory.Text = "Danh mục";
            _cboCategory.Location = new Point(12, 433);
            _cboCategory.Name = "_cboCategory";
            _cboCategory.Size = new Size(250, 28);
            _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // 
            // Action buttons
            // 
            _btnAdd.Location = new Point(12, 480);
            _btnAdd.Name = "_btnAdd";
            _btnAdd.Size = new Size(78, 32);
            _btnAdd.Text = "Thêm";
            _btnAdd.UseVisualStyleBackColor = true;
            _btnAdd.Click += btnAdd_Click;
            _btnUpdate.Location = new Point(96, 480);
            _btnUpdate.Name = "_btnUpdate";
            _btnUpdate.Size = new Size(91, 32);
            _btnUpdate.Text = "Cập nhật";
            _btnUpdate.UseVisualStyleBackColor = true;
            _btnUpdate.Click += btnUpdate_Click;
            _btnDelete.Location = new Point(193, 480);
            _btnDelete.Name = "_btnDelete";
            _btnDelete.Size = new Size(75, 32);
            _btnDelete.Text = "Xóa";
            _btnDelete.UseVisualStyleBackColor = true;
            _btnDelete.Click += btnDelete_Click;
            _btnClear.Location = new Point(12, 520);
            _btnClear.Name = "_btnClear";
            _btnClear.Size = new Size(100, 30);
            _btnClear.Text = "Xóa trắng";
            _btnClear.UseVisualStyleBackColor = true;
            _btnClear.Click += btnClear_Click;
            // 
            // Data grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Location = new Point(280, 60);
            _grid.MultiSelect = false;
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.RowHeadersWidth = 51;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Size = new Size(684, 490);
            _grid.CellClick += Grid_CellClick;
            // 
            // FormProductManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 565);
            Controls.Add(_grid);
            Controls.Add(_lblCategory);
            Controls.Add(_lblStock);
            Controls.Add(_lblPrice);
            Controls.Add(_lblName);
            Controls.Add(_lblBarcode);
            Controls.Add(_lblId);
            Controls.Add(_btnClear);
            Controls.Add(_btnDelete);
            Controls.Add(_btnUpdate);
            Controls.Add(_btnAdd);
            Controls.Add(_cboCategory);
            Controls.Add(_txtStock);
            Controls.Add(_txtPrice);
            Controls.Add(_txtName);
            Controls.Add(_txtBarcode);
            Controls.Add(_txtId);
            Controls.Add(_btnLoad);
            Controls.Add(_btnSearch);
            Controls.Add(_txtKeyword);
            MinimumSize = new Size(950, 520);
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Sản phẩm";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

    }
}
