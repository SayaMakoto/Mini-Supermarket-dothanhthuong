using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormQuickReport : Form
    {
        private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Width = 130 };
        private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Width = 130 };
        private readonly Label _orders = new() { AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
        private readonly Label _revenue = new() { AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
        private readonly Label _bestSeller = new() { AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold) };
        private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FormQuickReport()
        {
            Text = "Báo cáo nhanh"; Padding = new Padding(18);
            _from.Value = DateTime.Today.AddDays(-6); _to.Value = DateTime.Today;
            var filter = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            filter.Controls.Add(new Label { Text = "Từ ngày", AutoSize = true, Padding = new Padding(0, 8, 4, 0) }); filter.Controls.Add(_from);
            filter.Controls.Add(new Label { Text = "Đến ngày", AutoSize = true, Padding = new Padding(12, 8, 4, 0) }); filter.Controls.Add(_to);
            var refresh = new Button { Name = "btnSearch", Text = "Xem báo cáo", Width = 140, Height = 32 }; refresh.Click += async (_, _) => await LoadReportAsync(); filter.Controls.Add(refresh);
            var cards = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(4) };
            _orders.Margin = new Padding(18); _revenue.Margin = new Padding(18); _bestSeller.Margin = new Padding(18);
            cards.Controls.Add(_orders); cards.Controls.Add(_revenue); cards.Controls.Add(_bestSeller);
            Controls.Add(_grid); Controls.Add(cards); Controls.Add(filter);
            ManagementFormStyle.Apply(this);
            _orders.ForeColor = Color.FromArgb(39, 91, 63);
            _revenue.ForeColor = Color.FromArgb(39, 91, 63);
            _bestSeller.ForeColor = Color.FromArgb(43, 52, 45);
            Load += async (_, _) => await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7077/api/") };
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                var orders = await client.GetFromJsonAsync<List<ReportOrder>>("orders") ?? [];
                var start = _from.Value.Date; var end = _to.Value.Date.AddDays(1);
                var filtered = orders.Where(order => order.OrderDate.ToLocalTime() >= start && order.OrderDate.ToLocalTime() < end).ToList();
                var details = new List<ReportDetail>();
                foreach (var order in filtered)
                {
                    var lines = await client.GetFromJsonAsync<List<ReportDetail>>($"orderdetails?orderId={order.OrderId}") ?? [];
                    details.AddRange(lines);
                }
                _orders.Text = $"Số hóa đơn: {filtered.Count:N0}";
                _revenue.Text = $"Doanh thu: {filtered.Sum(order => order.TotalAmount):N0} ₫";
                var best = details.GroupBy(item => item.ProductName).Select(group => new { Name = group.Key, Quantity = group.Sum(item => item.Quantity) }).OrderByDescending(item => item.Quantity).FirstOrDefault();
                _bestSeller.Text = best == null ? "Bán chạy nhất: Chưa có dữ liệu" : $"Bán chạy nhất: {best.Name} ({best.Quantity})";
                _grid.DataSource = filtered.Select(order => new { order.OrderId, order.OrderDate, order.Username, order.CustomerName, order.TotalAmount }).OrderByDescending(order => order.OrderDate).ToList();
                if (_grid.Columns[nameof(ReportOrder.OrderDate)] is { } dateColumn) dateColumn.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (_grid.Columns[nameof(ReportOrder.OrderDate)] is { } orderDateColumn) orderDateColumn.HeaderText = "Ngày lập";
                if (_grid.Columns[nameof(ReportOrder.TotalAmount)] is { } totalColumn) { totalColumn.HeaderText = "Doanh thu"; totalColumn.DefaultCellStyle.Format = "N0"; }
                if (_grid.Columns[nameof(ReportOrder.OrderId)] is { } idColumn) idColumn.HeaderText = "Hóa đơn";
                if (_grid.Columns[nameof(ReportOrder.Username)] is { } userColumn) userColumn.HeaderText = "Thu ngân";
                if (_grid.Columns[nameof(ReportOrder.CustomerName)] is { } customerColumn) customerColumn.HeaderText = "Khách hàng";
            }
            catch (Exception ex) { MessageBox.Show($"Không tải được báo cáo: {ex.Message}", "Lỗi"); }
        }

        private sealed class ReportOrder { public int OrderId { get; set; } public DateTime OrderDate { get; set; } public decimal TotalAmount { get; set; } public string Username { get; set; } = ""; public string CustomerName { get; set; } = ""; }
        private sealed class ReportDetail { public string ProductName { get; set; } = ""; public int Quantity { get; set; } }
    }
}
