using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        internal static async Task<T> ReadAsync<T>(string endpoint) where T : class
        {
            using var response = await SendAsync(HttpMethod.Get, endpoint);
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new InvalidOperationException("API trả về dữ liệu trống.");
        }

        internal static async Task WriteAsync(HttpMethod method, string endpoint, object? body = null)
        {
            using var response = await SendAsync(method, endpoint, body);
        }

        private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string endpoint, object? body = null)
        {
            using var request = new HttpRequestMessage(method, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            if (body is not null) request.Content = JsonContent.Create(body);
            var response = await _client.SendAsync(request);
            if (response.IsSuccessStatusCode) return response;

            using (response)
            {
                var error = await ReadErrorAsync(response, $"API trả lỗi HTTP {(int)response.StatusCode}.");
                throw new HttpRequestException(error, null, response.StatusCode);
            }
        }

        internal static async Task<string> ReadErrorAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (body.RootElement.TryGetProperty("message", out var message) &&
                    message.GetString() is { Length: > 0 } detail)
                {
                    return detail;
                }

                if (body.RootElement.TryGetProperty("errors", out var errors))
                {
                    return string.Join(Environment.NewLine, errors.EnumerateObject()
                        .SelectMany(field => field.Value.EnumerateArray())
                        .Select(error => error.GetString()));
                }
            }
            catch (JsonException)
            {
                // Một số phản hồi HTTP không có nội dung JSON.
            }

            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Forbidden => "Tài khoản hiện tại không có quyền thực hiện thao tác này.",
                System.Net.HttpStatusCode.Unauthorized => "Phiên đăng nhập đã hết hiệu lực. Hãy đăng xuất rồi đăng nhập lại.",
                _ => fallback
            };
        }

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/") // Nhớ chỉnh số Port khớp với API của bạn
        };

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            using var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                return true;
            }
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) return false;
            throw new HttpRequestException(await ReadErrorAsync(response, $"API trả lỗi HTTP {(int)response.StatusCode}."), null,
                response.StatusCode);
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var response = await SendAsync(HttpMethod.Get, endpoint);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
