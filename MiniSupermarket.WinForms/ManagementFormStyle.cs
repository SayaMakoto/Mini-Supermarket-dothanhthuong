namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Dùng chung kiểu hiển thị cơ bản cho các màn hình quản lý.
    /// </summary>
    internal static class ManagementFormStyle
    {
        private static readonly Color Canvas = Color.FromArgb(246, 248, 245);
        private static readonly Color Forest = Color.FromArgb(39, 91, 63);
        private static readonly Color ForestHover = Color.FromArgb(31, 73, 50);
        private static readonly Color Mint = Color.FromArgb(229, 240, 231);
        private static readonly Color Ink = Color.FromArgb(43, 52, 45);
        private static readonly Color Muted = Color.FromArgb(105, 117, 108);
        private static readonly Color Danger = Color.FromArgb(179, 61, 54);

        public static void Apply(Form form)
        {
            form.BackColor = Canvas;
            form.ForeColor = Ink;
            form.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);

            foreach (var button in form.Controls.OfType<Button>())
            {
                button.Height = 32;
                button.Font = form.Font;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Color.FromArgb(211, 220, 212);
                button.BackColor = Color.White;
                button.ForeColor = Ink;
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;

                if (button.Name.Contains("Search", StringComparison.OrdinalIgnoreCase))
                {
                    button.Width = 100;
                    SetPrimary(button);
                }
                else if (button.Name.Contains("Load", StringComparison.OrdinalIgnoreCase)) { button.Width = 88; button.Text = "Tải lại"; }
                else if (button.Name.Contains("Update", StringComparison.OrdinalIgnoreCase)) { button.Width = 94; button.Text = "Cập nhật"; SetPrimary(button); }
                else if (button.Name.Contains("Clear", StringComparison.OrdinalIgnoreCase)) button.Width = 100;
                else if (button.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase))
                {
                    button.Width = 75;
                    button.BackColor = Color.FromArgb(255, 242, 240);
                    button.ForeColor = Danger;
                    button.FlatAppearance.BorderColor = Color.FromArgb(236, 199, 194);
                }
                else if (button.Name.Contains("Add", StringComparison.OrdinalIgnoreCase)) { button.Width = 78; SetPrimary(button); }

                button.FlatAppearance.MouseOverBackColor = button.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(252, 224, 221)
                    : button.Name.Contains("Add", StringComparison.OrdinalIgnoreCase)
                        || button.Name.Contains("Update", StringComparison.OrdinalIgnoreCase)
                        || button.Name.Contains("Search", StringComparison.OrdinalIgnoreCase)
                            ? ForestHover
                            : Mint;
            }

            foreach (var textBox in form.Controls.OfType<TextBox>())
            {
                textBox.Font = form.Font;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = textBox.ReadOnly ? Color.FromArgb(239, 243, 239) : Color.White;
                textBox.ForeColor = textBox.ReadOnly ? Muted : Ink;
            }

            foreach (var comboBox in form.Controls.OfType<ComboBox>())
            {
                comboBox.Font = form.Font;
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.BackColor = Color.White;
                comboBox.ForeColor = Ink;
            }

            foreach (var label in form.Controls.OfType<Label>())
                label.Font = form.Font;

            foreach (var grid in form.Controls.OfType<DataGridView>())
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
                grid.BorderStyle = BorderStyle.FixedSingle;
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
