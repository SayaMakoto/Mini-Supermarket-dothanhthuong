namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;
        protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            txtBarcode = new TextBox(); btnAddBarcode = new Button(); txtCustomerSearch = new TextBox();
            btnFindCustomer = new Button(); lblCustomer = new Label(); gridCart = new DataGridView();
            nudQuantity = new NumericUpDown(); btnAddSelected = new Button(); lblTotal = new Label();
            txtCashReceived = new TextBox(); lblChange = new Label(); btnCheckout = new Button(); btnCancel = new Button();
            gridProducts = new DataGridView(); lblBarcode = new Label(); lblCustomerSearch = new Label(); lblCash = new Label();
            var root = new TableLayoutPanel(); var workArea = new TableLayoutPanel(); var left = new TableLayoutPanel();
            var right = new TableLayoutPanel(); var customerBox = new GroupBox(); var paymentBox = new GroupBox();
            var scanRow = new TableLayoutPanel(); var cartActions = new FlowLayoutPanel(); var productActions = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)gridCart).BeginInit(); ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridProducts).BeginInit(); SuspendLayout();

            root.Dock = DockStyle.Fill; root.Padding = new Padding(12); root.ColumnCount = 1; root.RowCount = 1;
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            workArea.Dock = DockStyle.Fill; workArea.ColumnCount = 2; workArea.RowCount = 1;
            workArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68)); workArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            workArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            left.Dock = DockStyle.Fill; left.Padding = new Padding(0, 0, 10, 0); left.ColumnCount = 1; left.RowCount = 4;
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 68)); left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); left.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));
            right.Dock = DockStyle.Fill; right.ColumnCount = 1; right.RowCount = 2;
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 190)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            lblBarcode.Text = "QUÉT / NHẬP MÃ VẠCH"; lblBarcode.Dock = DockStyle.Top; lblBarcode.Height = 24;
            lblBarcode.Font = new Font("Segoe UI Semibold", 10F);
            scanRow.Dock = DockStyle.Fill; scanRow.ColumnCount = 2; scanRow.RowCount = 1;
            scanRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); scanRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104));
            txtBarcode.Dock = DockStyle.Fill; txtBarcode.Margin = new Padding(0, 2, 8, 4); txtBarcode.MinimumSize = new Size(80, 0);
            txtBarcode.PlaceholderText = "Quét mã vạch rồi nhấn Enter"; txtBarcode.KeyDown += txtBarcode_KeyDown;
            btnAddBarcode.Name = "btnAddBarcode"; btnAddBarcode.Dock = DockStyle.Fill; btnAddBarcode.Margin = new Padding(0, 2, 0, 4); btnAddBarcode.MinimumSize = Size.Empty;
            btnAddBarcode.Text = "Thêm SP"; btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnAddBarcode.Click += btnAddBarcode_Click;
            scanRow.Controls.Add(txtBarcode, 0, 0); scanRow.Controls.Add(btnAddBarcode, 1, 0);

            StyleGrid(gridCart); gridCart.Dock = DockStyle.Fill; gridCart.Margin = new Padding(0, 4, 0, 4);
            gridCart.AutoGenerateColumns = false; gridCart.ColumnHeadersVisible = true; gridCart.ColumnHeadersHeight = 34;
            gridCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", HeaderText = "Mã vạch", DataPropertyName = "Barcode", FillWeight = 20 });
            gridCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Sản phẩm", DataPropertyName = "ProductName", FillWeight = 28 });
            gridCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Số lượng", DataPropertyName = "Quantity", FillWeight = 12 });
            gridCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "UnitPrice", HeaderText = "Đơn giá", DataPropertyName = "UnitPrice", FillWeight = 18 });
            gridCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Thành tiền", DataPropertyName = "Subtotal", FillWeight = 22 });
            gridCart.Columns["UnitPrice"].DefaultCellStyle.Format = "N0"; gridCart.Columns["Subtotal"].DefaultCellStyle.Format = "N0";
            var cartTitle = new Label { Text = "DANH SÁCH SẢN PHẨM", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 10F), TextAlign = ContentAlignment.MiddleLeft };
            cartActions.Dock = DockStyle.Fill; cartActions.FlowDirection = FlowDirection.LeftToRight; cartActions.WrapContents = false;
            cartActions.Controls.Add(cartTitle);

            productActions.Dock = DockStyle.Fill; productActions.WrapContents = false; productActions.FlowDirection = FlowDirection.LeftToRight;
            var productTitle = new Label { Text = "", AutoSize = true };
            nudQuantity.Minimum = 1; nudQuantity.Maximum = 100000; nudQuantity.Value = 1; nudQuantity.Size = new Size(82, 30); nudQuantity.Margin = new Padding(0, 5, 8, 0);
            btnAddSelected.Name = "btnAddSelected"; btnAddSelected.Text = "Thêm vào giỏ"; btnAddSelected.Size = new Size(132, 34); btnAddSelected.Margin = new Padding(0, 3, 0, 0); btnAddSelected.Click += btnAddSelected_Click;
            btnCancel.Name = "btnCancel"; btnCancel.Text = "Hủy giỏ"; btnCancel.Dock = DockStyle.Top; btnCancel.Height = 42; btnCancel.Click += btnCancel_Click;
            productActions.Controls.Add(productTitle); productActions.Controls.Add(nudQuantity); productActions.Controls.Add(btnAddSelected);

            customerBox.Text = "  THÔNG TIN KHÁCH HÀNG  "; customerBox.Dock = DockStyle.Fill; customerBox.Padding = new Padding(12);
            lblCustomerSearch.Text = "Số điện thoại khách hàng"; lblCustomerSearch.Location = new Point(14, 28); lblCustomerSearch.AutoSize = true;
            txtCustomerSearch.Location = new Point(14, 52); txtCustomerSearch.Size = new Size(210, 30); txtCustomerSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; txtCustomerSearch.Margin = new Padding(0); txtCustomerSearch.MaximumSize = new Size(260, 30);
            txtCustomerSearch.PlaceholderText = "Nhập số điện thoại";
            btnFindCustomer.Name = "btnFindCustomer"; btnFindCustomer.Text = "Tìm"; btnFindCustomer.Size = new Size(72, 32); btnFindCustomer.Location = new Point(230, 51); btnFindCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnFindCustomer.Click += btnFindCustomer_Click;
            lblCustomer.Text = ""; lblCustomer.Location = new Point(14, 98); lblCustomer.Size = new Size(290, 55); lblCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; lblCustomer.Font = new Font("Segoe UI Semibold", 10F);
            customerBox.Controls.AddRange([lblCustomerSearch, txtCustomerSearch, btnFindCustomer, lblCustomer]);

            paymentBox.Text = "  THANH TOÁN  "; paymentBox.Dock = DockStyle.Fill; paymentBox.Padding = new Padding(14);
            var paymentContent = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(4) };
            paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 54)); paymentContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            lblTotal.Text = "TỔNG TIỀN THANH TOÁN: 0 ₫"; lblTotal.Dock = DockStyle.Fill; lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold); lblTotal.ForeColor = Color.FromArgb(174, 65, 55); lblTotal.AutoEllipsis = true; lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            lblChange.Text = "Tiền thừa trả khách: 0 ₫"; lblChange.Dock = DockStyle.Fill; lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblChange.ForeColor = Color.FromArgb(35, 91, 63);
            lblCash.Text = "Tiền khách đưa (₫)"; lblCash.Dock = DockStyle.Fill; lblCash.TextAlign = ContentAlignment.MiddleLeft;
            txtCashReceived.Dock = DockStyle.Fill; txtCashReceived.Margin = new Padding(0, 2, 0, 6); txtCashReceived.PlaceholderText = "Nhập số tiền"; txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            btnCheckout.Name = "btnCheckout"; btnCheckout.Text = "THANH TOÁN  (F9)"; btnCheckout.Dock = DockStyle.Fill; btnCheckout.Margin = new Padding(0, 5, 0, 5); btnCheckout.Click += btnCheckout_Click;
            paymentContent.Controls.Add(lblTotal, 0, 0); paymentContent.Controls.Add(lblChange, 0, 1);
            paymentContent.Controls.Add(lblCash, 0, 2); paymentContent.Controls.Add(txtCashReceived, 0, 3);
            paymentContent.Controls.Add(btnCheckout, 0, 4); paymentContent.Controls.Add(btnCancel, 0, 5);
            paymentBox.Controls.Add(paymentContent);

            left.Controls.Add(scanRow, 0, 0); left.Controls.Add(gridCart, 0, 1); left.Controls.Add(cartActions, 0, 2);
            right.Controls.Add(customerBox, 0, 0); right.Controls.Add(paymentBox, 0, 1);
            workArea.Controls.Add(left, 0, 0); workArea.Controls.Add(right, 1, 0); root.Controls.Add(workArea, 0, 0);
            AutoScaleDimensions = new SizeF(8, 20); AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1224, 642); MinimumSize = new Size(1000, 600);
            Controls.Add(root); Name = "FormPOS"; Text = "Bán hàng POS"; KeyPreview = true; KeyDown += FormPOS_KeyDown; Load += FormPOS_Load;
            ((System.ComponentModel.ISupportInitialize)gridCart).EndInit(); ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit(); ((System.ComponentModel.ISupportInitialize)gridProducts).EndInit(); ResumeLayout(false);
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false; grid.RowHeadersVisible = false;
        }

        private TextBox txtBarcode = null!, txtCustomerSearch = null!, txtCashReceived = null!;
        private Button btnAddBarcode = null!, btnFindCustomer = null!, btnAddSelected = null!, btnCheckout = null!, btnCancel = null!;
        private Label lblCustomer = null!, lblTotal = null!, lblChange = null!, lblBarcode = null!, lblCustomerSearch = null!, lblCash = null!;
        private DataGridView gridCart = null!, gridProducts = null!; private NumericUpDown nudQuantity = null!;
    }
}
