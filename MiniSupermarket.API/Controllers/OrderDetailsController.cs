using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public OrderDetailsController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? orderId)
        {
            var query = _context.OrderDetails.AsNoTracking().AsQueryable();
            if (orderId.HasValue) query = query.Where(detail => detail.OrderId == orderId.Value);
            if (!User.IsInRole("Admin"))
                query = query.Where(detail => detail.Order!.User!.Username == User.FindFirstValue(ClaimTypes.Name));

            var details = await query.OrderBy(detail => detail.OrderId)
                .Select(detail => new OrderDetailResponseDto
                {
                    OrderDetailId = detail.OrderDetailId,
                    OrderId = detail.OrderId,
                    ProductId = detail.ProductId,
                    ProductName = detail.Product!.ProductName,
                    Barcode = detail.Product.Barcode,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    Subtotal = detail.Quantity * detail.UnitPrice
                }).ToListAsync();
            return Ok(details);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var detail = await _context.OrderDetails.AsNoTracking()
                .Where(item => item.OrderDetailId == id)
                .Select(item => new OrderDetailResponseDto
                {
                    OrderDetailId = item.OrderDetailId,
                    OrderId = item.OrderId,
                    ProductId = item.ProductId,
                    ProductName = item.Product!.ProductName,
                    Barcode = item.Product.Barcode,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Quantity * item.UnitPrice
                }).FirstOrDefaultAsync();
            if (detail == null) return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn!" });
            if (!await CanAccessOrderAsync(detail.OrderId)) return Forbid();
            return Ok(detail);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDetailWriteDto request)
        {
            var order = await _context.Orders.Include(item => item.User)
                .FirstOrDefaultAsync(item => item.OrderId == request.OrderId);
            if (order == null) return BadRequest(new { message = "Hóa đơn không tồn tại!" });
            if (!CanAccessOrder(order)) return Forbid();

            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null) return BadRequest(new { message = "Sản phẩm không tồn tại!" });
            if (product.StockQuantity < request.Quantity)
                return Conflict(new { message = "Số lượng tồn kho không đủ!" });

            var detail = new OrderDetail
            {
                OrderId = order.OrderId,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            };
            product.StockQuantity -= detail.Quantity;
            _context.OrderDetails.Add(detail);
            await RecalculateTotalAsync(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = detail.OrderDetailId }, new
            {
                detail.OrderDetailId,
                detail.OrderId,
                detail.ProductId,
                detail.Quantity,
                detail.UnitPrice,
                Subtotal = detail.Subtotal
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderDetailUpdateDto request)
        {
            var detail = await _context.OrderDetails.Include(item => item.Order)!.ThenInclude(order => order!.User)
                .Include(item => item.Product).FirstOrDefaultAsync(item => item.OrderDetailId == id);
            if (detail == null) return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn cần cập nhật!" });
            if (!CanAccessOrder(detail.Order!)) return Forbid();

            var nextProduct = await _context.Products.FindAsync(request.ProductId);
            if (nextProduct == null) return BadRequest(new { message = "Sản phẩm không tồn tại!" });
            var currentProduct = detail.Product!;

            if (nextProduct.ProductId == currentProduct.ProductId)
            {
                var difference = request.Quantity - detail.Quantity;
                if (difference > 0 && nextProduct.StockQuantity < difference)
                    return Conflict(new { message = "Số lượng tồn kho không đủ!" });
                nextProduct.StockQuantity -= difference;
            }
            else
            {
                if (nextProduct.StockQuantity < request.Quantity)
                    return Conflict(new { message = "Số lượng tồn kho không đủ!" });
                currentProduct.StockQuantity += detail.Quantity;
                nextProduct.StockQuantity -= request.Quantity;
            }

            detail.ProductId = nextProduct.ProductId;
            detail.Product = nextProduct;
            detail.Quantity = request.Quantity;
            detail.UnitPrice = nextProduct.Price;
            await RecalculateTotalAsync(detail.Order!);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _context.OrderDetails.Include(item => item.Order)
                .Include(item => item.Product).FirstOrDefaultAsync(item => item.OrderDetailId == id);
            if (detail == null) return NotFound(new { message = "Không tìm thấy chi tiết hóa đơn cần xóa!" });

            detail.Product!.StockQuantity += detail.Quantity;
            var order = detail.Order!;
            _context.OrderDetails.Remove(detail);
            await RecalculateTotalAsync(order, id);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool CanAccessOrder(Order order) =>
            User.IsInRole("Admin") || order.User?.Username == User.FindFirstValue(ClaimTypes.Name);

        private async Task<bool> CanAccessOrderAsync(int orderId)
        {
            if (User.IsInRole("Admin")) return true;
            var username = User.FindFirstValue(ClaimTypes.Name);
            return await _context.Orders.AnyAsync(order => order.OrderId == orderId && order.User!.Username == username);
        }

        private async Task RecalculateTotalAsync(Order order, int? excludedDetailId = null)
        {
            var details = _context.OrderDetails.Where(detail => detail.OrderId == order.OrderId);
            if (excludedDetailId.HasValue)
                details = details.Where(detail => detail.OrderDetailId != excludedDetailId.Value);
            order.TotalAmount = await details.SumAsync(detail => (decimal?)(detail.Quantity * detail.UnitPrice)) ?? 0;
        }
    }

    public class OrderDetailWriteDto
    {
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int OrderId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, 100000)]
        public int Quantity { get; set; }
    }

    public class OrderDetailUpdateDto
    {
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, 100000)]
        public int Quantity { get; set; }
    }

    public class OrderDetailResponseDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
    }
}
