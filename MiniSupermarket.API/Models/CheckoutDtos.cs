using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // Một dòng sản phẩm gửi từ màn hình POS. Giá được lấy từ database phía API.
    public class CartItemCheckoutDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm phải là số nguyên dương.")]
        public int ProductId { get; set; }

        [Range(1, 100000, ErrorMessage = "Số lượng sản phẩm phải từ 1 đến 100000.")]
        public int Quantity { get; set; }
    }

    // CustomerId có thể null cho khách lẻ; thu ngân lấy từ JWT, không nhận từ body.
    public class CheckoutRequestDto
    {
        public int? CustomerId { get; set; }

        [Range(typeof(decimal), "0", "999999999", ErrorMessage = "Số tiền khách đưa phải từ 0 đến 999999999.")]
        public decimal CashReceived { get; set; }

        public List<CartItemCheckoutDto> Items { get; set; } = [];
    }
}
