using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UsersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users.AsNoTracking()
                .Select(user => new UserResponseDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt
                }).ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.AsNoTracking()
                .Where(account => account.UserId == id)
                .Select(account => new UserResponseDto
                {
                    UserId = account.UserId,
                    Username = account.Username,
                    FullName = account.FullName,
                    Role = account.Role,
                    IsActive = account.IsActive,
                    CreatedAt = account.CreatedAt
                }).FirstOrDefaultAsync();

            return user == null ? NotFound(new { message = "Không tìm thấy tài khoản!" }) : Ok(user);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc username cần tìm!" });

            keyword = keyword.Trim();
            var users = await _context.Users.AsNoTracking()
                .Where(user => user.Username.Contains(keyword) || user.FullName.Contains(keyword))
                .Select(user => new UserResponseDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt
                }).ToListAsync();

            return Ok(users);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] UserWriteDto request)
        {
            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(user => user.Username == username))
                return Conflict(new { message = "Username đã tồn tại!" });

            var user = new User
            {
                Username = username,
                FullName = request.FullName.Trim(),
                Role = request.Role,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, ToResponse(user));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản cần cập nhật!" });

            if (!string.IsNullOrWhiteSpace(request.Password) && request.Password.Length < 6)
                return BadRequest(new { message = "Mật khẩu mới phải có ít nhất 6 ký tự!" });

            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(account => account.UserId != id && account.Username == username))
                return Conflict(new { message = "Username đã được tài khoản khác sử dụng!" });

            if (user.Username == User.FindFirstValue(ClaimTypes.Name) && !request.IsActive)
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });

            if (user.Role == "Admin" && user.IsActive &&
                (request.Role != "Admin" || !request.IsActive) &&
                await _context.Users.CountAsync(account => account.Role == "Admin" && account.IsActive) <= 1)
                return Conflict(new { message = "Hệ thống phải còn ít nhất một Admin đang hoạt động!" });

            user.Username = username;
            user.FullName = request.FullName.Trim();
            user.Role = request.Role;
            user.IsActive = request.IsActive;
            if (!string.IsNullOrWhiteSpace(request.Password))
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản cần xóa!" });

            if (user.Username == User.FindFirstValue(ClaimTypes.Name))
                return BadRequest(new { message = "Không thể xóa tài khoản đang đăng nhập!" });

            if (user.Role == "Admin" && user.IsActive &&
                await _context.Users.CountAsync(account => account.Role == "Admin" && account.IsActive) <= 1)
                return Conflict(new { message = "Không thể xóa Admin đang hoạt động cuối cùng!" });

            _context.Users.Remove(user);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Tài khoản đang được liên kết với hóa đơn nên không thể xóa." });
            }

            return NoContent();
        }

        private static UserResponseDto ToResponse(User user) => new()
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public class UserWriteDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(6)]
        public string Password { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.RegularExpression("^(Admin|Cashier|Warehouse)$")]
        public string Role { get; set; } = "Cashier";
        public bool IsActive { get; set; } = true;
    }

    public class UserUpdateDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;
        public string? Password { get; set; }
        [System.ComponentModel.DataAnnotations.RegularExpression("^(Admin|Cashier|Warehouse)$")]
        public string Role { get; set; } = "Cashier";
        public bool IsActive { get; set; } = true;
    }

    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
