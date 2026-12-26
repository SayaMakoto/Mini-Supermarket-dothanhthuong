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
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public OrdersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var isAdmin = User.IsInRole("Admin");
            var username = User.FindFirstValue(ClaimTypes.Name);
            var query = _context.Orders.AsNoTracking();
            if (!isAdmin) query = query.Where(order => order.User!.Username == username);

            var orders = await query.OrderByDescending(order => order.OrderDate)
                .Select(order => new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    UserId = order.UserId,
                    Username = order.User!.Username,
                    CustomerId = order.CustomerId,
                    CustomerName = order.Customer == null ? "Khách lẻ" : order.Customer.CustomerName
                }).ToListAsync();
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders.AsNoTracking()
                .Where(item => item.OrderId == id)
                .Select(item => new OrderResponseDto
                {
                    OrderId = item.OrderId,
                    OrderDate = item.OrderDate,
                    TotalAmount = item.TotalAmount,
                    UserId = item.UserId,
                    Username = item.User!.Username,
                    CustomerId = item.CustomerId,
                    CustomerName = item.Customer == null ? "Khách lẻ" : item.Customer.CustomerName
                }).FirstOrDefaultAsync();

            if (order == null) return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            if (!User.IsInRole("Admin") && order.Username != User.FindFirstValue(ClaimTypes.Name))
                return Forbid();
            return Ok(order);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập mã hóa đơn hoặc username!" });

            keyword = keyword.Trim();
            var query = _context.Orders.AsNoTracking();
            if (int.TryParse(keyword, out int orderId))
                query = query.Where(order => order.OrderId == orderId || order.User!.Username.Contains(keyword));
            else
                query = query.Where(order => order.User!.Username.Contains(keyword));
            if (!User.IsInRole("Admin"))
                query = query.Where(order => order.User!.Username == User.FindFirstValue(ClaimTypes.Name));

            var result = await query.Select(order => new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                UserId = order.UserId,
                Username = order.User!.Username,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer == null ? "Khách lẻ" : order.Customer.CustomerName
            }).ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderWriteDto request)
        {
            var userId = request.UserId;
            if (!User.IsInRole("Admin"))
            {
                var username = User.FindFirstValue(ClaimTypes.Name);
                var currentUserId = await _context.Users.Where(user => user.Username == username)
                    .Select(user => (int?)user.UserId).FirstOrDefaultAsync();
                if (currentUserId == null) return Unauthorized();
                userId = currentUserId.Value;
            }

            if (!await _context.Users.AnyAsync(user => user.UserId == userId && user.IsActive))
                return BadRequest(new { message = "Tài khoản nhân viên không hợp lệ hoặc đã bị khóa!" });
            if (request.CustomerId.HasValue &&
                !await _context.Customers.AnyAsync(customer => customer.CustomerId == request.CustomerId.Value))
                return BadRequest(new { message = "Không tìm thấy khách hàng được chọn!" });

            var order = new Order
            {
                OrderDate = request.OrderDate == default ? DateTime.UtcNow : request.OrderDate.ToUniversalTime(),
                UserId = userId,
                CustomerId = request.CustomerId,
                TotalAmount = 0
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }

        // POST: api/orders/checkout - Tạo hóa đơn và trừ tồn kho trong cùng một giao dịch
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            if (request.Items.Any(item => item.ProductId <= 0 || item.Quantity <= 0))
                return BadRequest(new { message = "Sản phẩm và số lượng phải hợp lệ!" });
            if (request.CustomerId.HasValue &&
                !await _context.Customers.AnyAsync(customer => customer.CustomerId == request.CustomerId.Value))
                return BadRequest(new { message = "Không tìm thấy khách hàng được chọn!" });

            var username = User.FindFirstValue(ClaimTypes.Name);
            var userId = await _context.Users.Where(user => user.Username == username && user.IsActive)
                .Select(user => (int?)user.UserId).FirstOrDefaultAsync();
            if (userId == null) return Unauthorized();

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var requested = request.Items.GroupBy(item => item.ProductId)
                .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));
            var products = await _context.Products.Where(product => requested.Keys.Contains(product.ProductId)).ToListAsync();
            if (products.Count != requested.Count)
                return BadRequest(new { message = "Giỏ hàng có sản phẩm không còn tồn tại!" });
            foreach (var product in products)
                if (product.StockQuantity < requested[product.ProductId])
                    return Conflict(new { message = $"Tồn kho của '{product.ProductName}' không đủ!" });

            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                UserId = userId.Value,
                CustomerId = request.CustomerId,
                TotalAmount = 0
            };
            _context.Orders.Add(order);
            foreach (var item in request.Items)
            {
                var product = products.Single(product => product.ProductId == item.ProductId);
                product.StockQuantity -= item.Quantity;
                _context.OrderDetails.Add(new OrderDetail
                {
                    Order = order,
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
                order.TotalAmount += product.Price * item.Quantity;
            }

            if (request.CashReceived < order.TotalAmount)
                return BadRequest(new { message = "Tiền khách đưa chưa đủ thanh toán!", total = order.TotalAmount });

            // Chỉ tích điểm cho hóa đơn gắn với khách hàng thành viên; làm tròn xuống.
            order.RewardPointsAwarded = request.CustomerId.HasValue
                ? (int)(order.TotalAmount / 10_000m)
                : 0;

            if (request.CustomerId.HasValue && order.RewardPointsAwarded > 0)
            {
                var customer = await _context.Customers
                    .SingleAsync(item => item.CustomerId == request.CustomerId.Value);
                customer.RewardPoints += order.RewardPointsAwarded;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { orderId = order.OrderId, total = order.TotalAmount,
                cashReceived = request.CashReceived, change = request.CashReceived - order.TotalAmount,
                rewardPointsAwarded = order.RewardPointsAwarded });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderWriteDto request)
        {
            var order = await _context.Orders.Include(item => item.User).FirstOrDefaultAsync(item => item.OrderId == id);
            if (order == null) return NotFound(new { message = "Không tìm thấy hóa đơn cần cập nhật!" });
            if (!User.IsInRole("Admin") && order.User?.Username != User.FindFirstValue(ClaimTypes.Name))
                return Forbid();

            var userId = request.UserId;
            if (!User.IsInRole("Admin")) userId = order.UserId;
            if (!await _context.Users.AnyAsync(user => user.UserId == userId && user.IsActive))
                return BadRequest(new { message = "Tài khoản nhân viên không hợp lệ hoặc đã bị khóa!" });
            if (request.CustomerId.HasValue &&
                !await _context.Customers.AnyAsync(customer => customer.CustomerId == request.CustomerId.Value))
                return BadRequest(new { message = "Không tìm thấy khách hàng được chọn!" });

            order.OrderDate = request.OrderDate == default ? order.OrderDate : request.OrderDate.ToUniversalTime();
            order.UserId = userId;
            order.CustomerId = request.CustomerId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.Include(item => item.OrderDetails)
                .FirstOrDefaultAsync(item => item.OrderId == id);
            if (order == null) return NotFound(new { message = "Không tìm thấy hóa đơn cần xóa!" });

            var productQuantities = order.OrderDetails.GroupBy(detail => detail.ProductId)
                .Select(group => new { ProductId = group.Key, Quantity = group.Sum(detail => detail.Quantity) });
            foreach (var item in productQuantities)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null) product.StockQuantity += item.Quantity;
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class OrderWriteDto
    {
        public DateTime OrderDate { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int UserId { get; set; }
        public int? CustomerId { get; set; }
    }

    public class OrderResponseDto : OrderWriteDto
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Username { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
    }

    public class CheckoutRequest
    {
        public int? CustomerId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0", "999999999")]
        public decimal CashReceived { get; set; }
        public List<CheckoutItem> Items { get; set; } = [];
    }

    public class CheckoutItem
    {
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int ProductId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, 100000)]
        public int Quantity { get; set; }
    }
}
