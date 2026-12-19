namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Location = new Point(300, 58);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(668, 495);
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtCustomerId
            // 
            lblCustomerId.AutoSize = true; lblCustomerId.Location = new Point(12, 58); lblCustomerId.Text = "Mã khách hàng";
            txtCustomerId.Location = new Point(12, 81);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.PlaceholderText = "Nhập mã khách hàng";
            txtCustomerId.Size = new Size(260, 27);
            txtCustomerId.TabIndex = 1;
            // 
            // txtCustomerName
            // 
            lblCustomerName.AutoSize = true; lblCustomerName.Location = new Point(12, 120); lblCustomerName.Text = "Tên khách hàng";
            txtCustomerName.Location = new Point(12, 143);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.PlaceholderText = "Nhập tên khách hàng";
            txtCustomerName.Size = new Size(260, 27);
            txtCustomerName.TabIndex = 2;
            // 
            // txtPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true; lblPhoneNumber.Location = new Point(12, 182); lblPhoneNumber.Text = "Số điện thoại";
            txtPhoneNumber.Location = new Point(12, 205);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.PlaceholderText = "Nhập số điện thoại";
            txtPhoneNumber.Size = new Size(260, 27);
            txtPhoneNumber.TabIndex = 3;
            // 
            // txtAddress
            // 
            lblAddress.AutoSize = true; lblAddress.Location = new Point(12, 244); lblAddress.Text = "Địa chỉ";
            txtAddress.Location = new Point(12, 267);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Nhập địa chỉ";
            txtAddress.Size = new Size(260, 27);
            txtAddress.TabIndex = 4;
            // 
            // txtRewardPoints
            // 
            lblRewardPoints.AutoSize = true; lblRewardPoints.Location = new Point(12, 306); lblRewardPoints.Text = "Điểm thưởng";
            txtRewardPoints.Location = new Point(12, 329);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.PlaceholderText = "Nhập điểm thưởng";
            txtRewardPoints.Size = new Size(260, 27);
            txtRewardPoints.TabIndex = 5;
            // 
            // txtKeyword
            // 
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Location = new Point(300, 14);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tìm kiếm theo tên...";
            txtKeyword.Size = new Size(410, 27);
            txtKeyword.TabIndex = 6;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            lblMembershipRank.AutoSize = true; lblMembershipRank.Location = new Point(12, 368); lblMembershipRank.Text = "Hạng thành viên";
            cboMembershipRank.Location = new Point(12, 391);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(260, 28);
            cboMembershipRank.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(718, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.Location = new Point(826, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(88, 32);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 438);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(78, 32);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(96, 438);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 32);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(198, 438);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 32);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            btnClear.Location = new Point(12, 478); btnClear.Name = "btnClear"; btnClear.Size = new Size(100, 32);
            btnClear.Text = "Xóa trắng"; btnClear.UseVisualStyleBackColor = true; btnClear.Click += btnClear_Click;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 565);
            MinimumSize = new Size(950, 520);
            Controls.Add(lblMembershipRank); Controls.Add(lblRewardPoints); Controls.Add(lblAddress);
            Controls.Add(lblPhoneNumber); Controls.Add(lblCustomerName); Controls.Add(lblCustomerId); Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtKeyword);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(dataGridView1);
            Name = "FormCustomerManagement";
            Text = "Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnSearch;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblCustomerId;
        private Label lblCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
    }
}
