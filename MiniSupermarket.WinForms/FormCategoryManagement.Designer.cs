namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            lblId = new Label();
            lblCategoryName = new Label();
            lblDescription = new Label();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // dgvCategories
            // 
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(300, 58);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.Size = new Size(668, 495);
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.TabIndex = 0;
            dgvCategories.CellClick += dgvCategories_CellClick;
            // 
            // txtId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(12, 58);
            lblId.Text = "Mã danh mục";
            txtId.Location = new Point(12, 81);
            txtId.Name = "txtId";
            txtId.Size = new Size(260, 27);
            txtId.ReadOnly = true;
            txtId.TabIndex = 1;
            txtId.PlaceholderText = "Nhập mã danh mục";
            // 
            // txtCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(12, 120);
            lblCategoryName.Text = "Tên danh mục";
            txtCategoryName.Location = new Point(12, 143);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(260, 27);
            txtCategoryName.TabIndex = 2;
            txtCategoryName.PlaceholderText = "Nhập tên danh mục";
            // 
            // txtDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 182);
            lblDescription.Text = "Mô tả";
            txtDescription.Location = new Point(12, 205);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(260, 27);
            txtDescription.TabIndex = 3;
            txtDescription.PlaceholderText = "Nhập mô tả danh mục";
            // 
            // txtKeyword
            // 
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(300, 14);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(410, 27);
            txtKeyword.TabIndex = 4;
            txtKeyword.PlaceholderText = "Nhập tên danh mục...";
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(826, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(88, 32);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 438);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(78, 32);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(96, 438);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 30);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(198, 438);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(718, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            //
            // btnClear
            //
            btnClear.Location = new Point(12, 478);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 32);
            btnClear.Text = "Xóa trắng";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 565);
            MinimumSize = new Size(950, 520);
            Controls.Add(lblId);
            Controls.Add(lblCategoryName);
            Controls.Add(lblDescription);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(txtId);
            Controls.Add(dgvCategories);
            Name = "FormCategoryManagement";
            Text = "Quản lý Danh mục";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Label lblId;
        private Label lblCategoryName;
        private Label lblDescription;
    }
}
