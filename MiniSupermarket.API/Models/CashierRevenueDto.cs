/*
 * Ho ten sinh vien: Do Thanh Thuong
 * Ma sinh vien: 2124110206
 * Mo ta: DTO hung du lieu ket qua thong ke tu Stored Procedure
 */

namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }
}
