namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Dùng chung kiểu hiển thị cơ bản cho các màn hình quản lý.
    /// </summary>
    internal static class ManagementFormStyle
    {
        private static readonly Color Canvas = Color.FromArgb(244, 247, 241);
        private static readonly Color Forest = Color.FromArgb(35, 91, 63);
        private static readonly Color ForestHover = Color.FromArgb(27, 73, 50);
        private static readonly Color Mint = Color.FromArgb(224, 239, 225);
        private static readonly Color Ink = Color.FromArgb(37, 51, 42);
        private static readonly Color Muted = Color.FromArgb(105, 119, 107);
        private static readonly Color Danger = Color.FromArgb(174, 65, 55);

        public static void Apply(Form form)
        {
            form.BackColor = Canvas;
            form.ForeColor = Ink;
            form.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);

            foreach (var button in Descendants(form).OfType<Button>())
            {
                if (form is not FormPOS) button.Height = 32;
                button.Font = form.Font;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Color.FromArgb(211, 220, 212);
                button.BackColor = Color.White;
                button.ForeColor = Ink;
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;

                if (button.Name is "btnAdd" or "_btnAdd") button.Text = "Thêm";
                else if (button.Name is "btnUpdate" or "_btnUpdate") button.Text = "Cập nhật";
                else if (button.Name is "btnDelete" or "_btnDelete") button.Text = "Xóa";
                else if (button.Name is "btnLoad" or "_btnLoad" or "btnClear" or "_btnClear") button.Text = "Tải lại";
                else if (button.Name == "btnResetPassword") button.Text = "Đặt lại mật khẩu";
                else if (button.Name == "btnToggleLock") button.Text = "Khóa / Mở khóa";

                if (button.Name is "btnSearch" or "_btnSearch")
                {
                    button.Width = Math.Max(button.Width, 100);
                    SetPrimary(button);
                }
                else if (button.Name is "btnLoad" or "_btnLoad" or "btnClear" or "_btnClear") button.Width = 88;
                else if (button.Name is "btnUpdate" or "_btnUpdate") { button.Width = 94; SetPrimary(button); }
                else if (button.Name is "btnDelete" or "_btnDelete")
                {
                    button.Width = 75;
                    button.BackColor = Color.FromArgb(255, 242, 240);
                    button.ForeColor = Danger;
                    button.FlatAppearance.BorderColor = Color.FromArgb(236, 199, 194);
                }
                else if (button.Name is "btnAdd" or "_btnAdd") { button.Width = 78; SetPrimary(button); }
                else if (button.Name == "btnToggleLock") button.Width = Math.Max(button.Width, 140);
                else if (button.Name == "btnResetPassword") button.Width = Math.Max(button.Width, 145);
                else if (button.Name is "btnAddBarcode" or "btnFindCustomer" or "btnAddSelected" or "btnCheckout") SetPrimary(button);
                else if (button.Name == "btnCancel")
                {
                    button.BackColor = Color.FromArgb(255, 242, 240);
                    button.ForeColor = Danger;
                    button.FlatAppearance.BorderColor = Color.FromArgb(236, 199, 194);
                }

                button.FlatAppearance.MouseOverBackColor = button.Name is "btnDelete" or "_btnDelete" or "btnCancel"
                    ? Color.FromArgb(252, 224, 221)
                    : button.Name is "btnAdd" or "_btnAdd" or "btnUpdate" or "_btnUpdate" or "btnSearch" or "_btnSearch"
                            ? ForestHover
                            : Mint;

            }

            foreach (var textBox in Descendants(form).OfType<TextBox>())
            {
                textBox.Font = form.Font;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = textBox.ReadOnly ? Color.FromArgb(239, 243, 239) : Color.White;
                textBox.ForeColor = textBox.ReadOnly ? Muted : Ink;
            }

            foreach (var comboBox in Descendants(form).OfType<ComboBox>())
            {
                comboBox.Font = form.Font;
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.BackColor = Color.White;
                comboBox.ForeColor = Ink;
            }

            foreach (var label in Descendants(form).OfType<Label>())
            {
                if (form is not FormPOS) label.Font = form.Font;
                if (label.Name.Contains("title", StringComparison.OrdinalIgnoreCase) || label.Name.Contains("header", StringComparison.OrdinalIgnoreCase))
                { label.ForeColor = Forest; label.Font = new Font("Segoe UI Semibold", 12F); }
            }

            foreach (var grid in Descendants(form).OfType<DataGridView>())
            {
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.MultiSelect = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.EnableHeadersVisualStyles = false;
                grid.RowTemplate.Height = 30;
                grid.ColumnHeadersHeight = 34;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Forest;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
                grid.DefaultCellStyle.BackColor = Color.White;
                grid.DefaultCellStyle.ForeColor = Ink;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 229, 211);
                grid.DefaultCellStyle.SelectionForeColor = Ink;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 250, 246);
                grid.GridColor = Color.FromArgb(226, 233, 226);
                grid.BackgroundColor = Color.White;
                grid.BorderStyle = BorderStyle.None;
            }
        }

        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (var descendant in Descendants(child)) yield return descendant;
            }
        }

        private static void SetPrimary(Button button)
        {
            button.BackColor = Forest;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = Forest;
        }
    }
}
