using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token, Tên đăng nhập & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Tên đăng nhập và họ tên nhân viên đang làm việc (Buổi 4)
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier / Warehouse) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Kiểm tra vai trò hiện tại có nằm trong danh sách được phép hay không (không phân biệt hoa thường)
        public static bool IsInRole(params string[] roles) =>
            roles.Any(r => string.Equals(r, CurrentRole, StringComparison.OrdinalIgnoreCase));

        // Xóa sạch phiên làm việc khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/") // Nhớ chỉnh số Port khớp với API của bạn
        };

        // HttpClient dùng chung cho các Form: mỗi lần truy cập đều gắn lại Bearer Token mới nhất
        public static HttpClient Client
        {
            get
            {
                _client.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(SessionManager.JwtToken)
                    ? null
                    : new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                return _client;
            }
        }

        // Hàm gọi API đăng nhập: thành công => lưu Token, Username, Role vào SessionManager
        // Trả về (true, "") nếu thành công, ngược lại (false, thông báo lỗi từ Server)
        public static async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                var root = doc.RootElement;
                SessionManager.JwtToken = root.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = root.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = root.TryGetProperty("username", out var u) ? u.GetString() ?? username : username;
                SessionManager.CurrentFullName = root.TryGetProperty("fullName", out var f) ? f.GetString() ?? string.Empty : string.Empty;
                return (true, string.Empty);
            }

            return (false, await ReadErrorMessageAsync(response, "Sai tài khoản hoặc mật khẩu!"));
        }

        // Đọc thông điệp lỗi { "message": "..." } mà API trả về; nếu không có thì dùng câu mặc định
        public static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                        return m.GetString() ?? fallback;
                    // Lỗi kiểm tra dữ liệu (400) dạng { errors: { Field: ["..."] } }
                    if (doc.RootElement.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in errs.EnumerateObject())
                            foreach (var item in prop.Value.EnumerateArray())
                                return item.GetString() ?? fallback;
                    }
                }
            }
            catch (Exception)
            {
                // Nội dung trả về không phải JSON: bỏ qua và dùng câu mặc định
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return "Bạn không có quyền thực hiện thao tác này!";
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return "Phiên làm việc hết hạn hoặc chưa đăng nhập!";
            return fallback;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            var response = await Client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
