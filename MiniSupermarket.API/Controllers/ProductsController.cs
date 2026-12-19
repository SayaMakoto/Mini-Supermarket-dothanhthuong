using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Select(product => new
                {
                    product.ProductId,
                    product.Barcode,
                    product.ProductName,
                    product.Price,
                    product.StockQuantity,
                    product.CategoryId,
                    CategoryName = product.Category!.CategoryName
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(item => item.ProductId == id)
                .Select(item => new
                {
                    item.ProductId,
                    item.Barcode,
                    item.ProductName,
                    item.Price,
                    item.StockQuantity,
                    item.CategoryId,
                    CategoryName = item.Category!.CategoryName
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });

            return Ok(product);
        }

        // GET: api/products/search?keyword=rau
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc mã vạch cần tìm!" });

            keyword = keyword.Trim();
            var products = await _context.Products
                .AsNoTracking()
                .Where(product => product.ProductName.Contains(keyword)
                               || product.Barcode.Contains(keyword))
                .Select(product => new
                {
                    product.ProductId,
                    product.Barcode,
                    product.ProductName,
                    product.Price,
                    product.StockQuantity,
                    product.CategoryId,
                    CategoryName = product.Category!.CategoryName
                })
                .ToListAsync();

            return Ok(products);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            newProduct.Barcode = newProduct.Barcode.Trim();
            newProduct.ProductName = newProduct.ProductName.Trim();

            if (await _context.Products.AnyAsync(product => product.Barcode == newProduct.Barcode))
                return Conflict(new { message = "Mã vạch này đã tồn tại trong hệ thống!" });

            if (!await _context.Categories.AnyAsync(category => category.CategoryId == newProduct.CategoryId))
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });

            // SQL Server tự sinh ProductId theo cấu hình IDENTITY
            newProduct.ProductId = 0;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // PUT: api/products/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });

            updateProduct.Barcode = updateProduct.Barcode.Trim();
            updateProduct.ProductName = updateProduct.ProductName.Trim();

            if (await _context.Products.AnyAsync(item =>
                    item.ProductId != id && item.Barcode == updateProduct.Barcode))
                return Conflict(new { message = "Mã vạch này đã được sản phẩm khác sử dụng!" });

            if (!await _context.Categories.AnyAsync(category => category.CategoryId == updateProduct.CategoryId))
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/products/5 - chỉ Admin được phép xóa sản phẩm
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
