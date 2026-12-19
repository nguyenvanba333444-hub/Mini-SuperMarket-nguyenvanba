using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")] // Đọc dữ liệu: mọi nhân viên (POS cần tra mã vạch)
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Truy vấn gốc: nối sẵn tên nhóm hàng và chiếu sang DTO
        private IQueryable<ProductResponseDto> ProductQuery() =>
            _context.Products.AsNoTracking().Select(p => new ProductResponseDto
            {
                ProductId = p.ProductId,
                Barcode = p.Barcode,
                ProductName = p.ProductName,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
            });

        // 1. READ: Toàn bộ sản phẩm
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await ProductQuery().OrderBy(p => p.ProductId).ToListAsync());
        }

        // 2. SEARCH: GET /api/products/search?keyword=abc&categoryId=2 (cả hai đều tùy chọn)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var query = ProductQuery();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }
            return Ok(await query.OrderBy(p => p.ProductId).ToListAsync());
        }

        // 3. READ: Tra cứu theo mã vạch (màn hình POS quét barcode)
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await ProductQuery().FirstOrDefaultAsync(p => p.Barcode == barcode.Trim());
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            }
            return Ok(product);
        }

        // 4. READ: Chi tiết theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await ProductQuery().FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }
            return Ok(product);
        }

        // 5. CREATE: Chỉ Admin & Warehouse
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string barcode = request.Barcode.Trim();
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == barcode))
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại trong hệ thống!" });
            }

            var product = new Product
            {
                Barcode = barcode,
                ProductName = request.ProductName.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId,
                SupplierId = request.SupplierId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, await ProductQuery().FirstAsync(p => p.ProductId == product.ProductId));
        }

        // 6. UPDATE: Chỉ Admin & Warehouse
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            string barcode = request.Barcode.Trim();
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != id))
            {
                return Conflict(new { message = "Mã vạch này đã được dùng cho sản phẩm khác!" });
            }

            product.Barcode = barcode;
            product.ProductName = request.ProductName.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            // SupplierId giữ nguyên nếu Client không gửi lên
            if (request.SupplierId.HasValue) product.SupplierId = request.SupplierId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. DELETE: Chỉ Admin & Warehouse
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            // Sản phẩm đã từng bán không được xóa (quan hệ Restrict với OrderDetails)
            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
            {
                return Conflict(new { message = "Sản phẩm đã phát sinh hóa đơn nên không thể xóa!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
