using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Helpers;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    // Quản trị tài khoản & phân quyền: CHỈ Admin được gọi (Buổi 4)
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private const string DefaultPassword = "123456";
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Danh sách nhân viên (không bao giờ trả về mật khẩu / chuỗi băm)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Users.AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new { id = u.UserId, username = u.Username, fullName = u.FullName, role = u.Role, isActive = u.IsActive })
                .ToListAsync();
            return Ok(list);
        }

        // 2. CREATE: Tạo tài khoản mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string username = request.Username.Trim();
            string role = Models.User.ValidRoles.FirstOrDefault(r => r.Equals(request.Role, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
            if (role == string.Empty)
            {
                return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận Admin, Cashier hoặc Warehouse." });
            }

            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var user = new Models.User
            {
                Username = username,
                FullName = request.FullName.Trim(),
                Role = role,
                IsActive = true,
                PasswordHash = PasswordHasher.Hash(request.Password, username)
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { id = user.UserId, username = user.Username, fullName = user.FullName, role = user.Role, isActive = user.IsActive });
        }

        // 3. UPDATE: Đặt lại mật khẩu (để trống => về mật khẩu mặc định 123456)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequestDto? request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            string newPassword = string.IsNullOrWhiteSpace(request?.NewPassword) ? DefaultPassword : request!.NewPassword!.Trim();
            if (newPassword.Length < 6)
            {
                return BadRequest(new { message = "Mật khẩu phải từ 6 ký tự trở lên!" });
            }

            user.PasswordHash = PasswordHasher.Hash(newPassword, user.Username);
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã đặt lại mật khẩu cho {user.Username}.", usedDefault = newPassword == DefaultPassword });
        }

        // 4. UPDATE: Khóa / Mở khóa tài khoản
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            // Không cho Admin tự khóa chính mình (tránh mất quyền quản trị)
            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Bạn không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { isActive = user.IsActive, message = user.IsActive ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản." });
        }
    }
}
