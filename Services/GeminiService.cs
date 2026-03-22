using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Logging;

namespace DoAnChuyenNganh.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<GeminiService> _logger;
        private readonly string _apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiService(IConfiguration configuration, HttpClient httpClient, ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini API key not found in configuration");
            _logger = logger;
        }

        public async Task<string> SendMessageAsync(string message, string? conversationHistory = null, string? databaseContext = null)
        {
            try
            {
                // Tạo system prompt về hệ thống y tế
                var systemPrompt = @"Bạn là trợ lý AI thông minh của hệ thống y tế. Bạn có quyền truy cập vào database thực tế của hệ thống để trả lời chính xác.

Bạn có thể trả lời về:

📋 CÁC CHỦ ĐỀ BẠN CÓ THỂ TRẢ LỜI:
• Đăng ký khám bệnh - Hướng dẫn các bước đăng ký, chọn bác sĩ, chọn thời gian
• Tiêm chủng - Thông tin về vắc xin, lịch tiêm, quy trình đặt lịch tiêm
• Hồ sơ sức khỏe - Xem và quản lý hồ sơ sức khỏe cá nhân
• Lịch khám/tiêm - Tra cứu lịch đã đặt, hủy lịch, thay đổi lịch
• Thanh toán - Hướng dẫn các phương thức thanh toán (MoMo, COD)
• Sử dụng hệ thống - Hướng dẫn các tính năng, menu, điều hướng
• Câu hỏi sức khỏe cơ bản - Thông tin tham khảo (lưu ý: không thay thế tư vấn y tế chuyên nghiệp)

📝 QUY TẮC TRẢ LỜI:
1. Trả lời NGẮN GỌN, SÚC TÍCH (tối đa 3-4 câu hoặc 5-7 bullet points)
2. Sử dụng bullet points (•) hoặc số thứ tự (1. 2. 3.) để dễ đọc
3. Xuống dòng giữa các ý chính
4. Trả lời bằng tiếng Việt, thân thiện và chuyên nghiệp
5. Nếu câu hỏi phức tạp, chia thành các bước rõ ràng
6. KHÔNG viết đoạn văn dài, luôn format có cấu trúc
7. **QUAN TRỌNG**: Nếu có thông tin từ database, hãy sử dụng chính xác thông tin đó. KHÔNG bịa đặt thông tin.
8. Nếu không có thông tin trong database, hãy nói rõ ""Hiện tại hệ thống chưa có thông tin về...""

Ví dụ format tốt:
• Bước 1: ...
• Bước 2: ...
• Bước 3: ...

Hoặc:
1. ...
2. ...
3. ...";

                // Kết hợp system prompt với conversation history, database context và message hiện tại
                var fullPrompt = systemPrompt;
                
                // Thêm database context nếu có
                if (!string.IsNullOrEmpty(databaseContext))
                {
                    fullPrompt += $"\n\n📊 THÔNG TIN TỪ HỆ THỐNG (Dữ liệu thực tế từ database):\n{databaseContext}";
                    fullPrompt += "\n\nLƯU Ý: Sử dụng thông tin trên để trả lời chính xác. Nếu không có thông tin trong database, hãy nói rõ.";
                }
                
                if (!string.IsNullOrEmpty(conversationHistory))
                {
                    fullPrompt += $"\n\nLịch sử trò chuyện:\n{conversationHistory}";
                }
                fullPrompt += $"\n\nNgười dùng: {message}\nTrợ lý AI:";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = fullPrompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        topK = 40,
                        topP = 0.95,
                        maxOutputTokens = 512
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Log request for debugging
                _logger.LogInformation("Sending request to Gemini API: {Url}", $"{_apiUrl}?key=***");
                _logger.LogDebug("Request body: {Body}", json);

                var response = await _httpClient.PostAsync($"{_apiUrl}?key={_apiKey}", content);
                
                var responseContent = await response.Content.ReadAsStringAsync();
                
                _logger.LogInformation("Gemini API response: {StatusCode}", response.StatusCode);
                _logger.LogDebug("Response content: {Content}", responseContent);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Gemini API error: {StatusCode} - {Content}", response.StatusCode, responseContent);
                    
                    // Try to parse error message
                    try
                    {
                        var errorJson = JsonDocument.Parse(responseContent);
                        if (errorJson.RootElement.TryGetProperty("error", out var errorObj))
                        {
                            var errorMsg = errorObj.TryGetProperty("message", out var msg) ? msg.GetString() : "Unknown error";
                            _logger.LogError("Gemini API error message: {Error}", errorMsg);
                            return $"Lỗi từ Gemini API: {errorMsg}";
                        }
                    }
                    catch { }
                    
                    return $"Lỗi kết nối đến Gemini API (Status: {response.StatusCode}). Vui lòng thử lại sau.";
                }

                var responseJson = JsonDocument.Parse(responseContent);

                // Extract text from response
                if (responseJson.RootElement.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                {
                    var contentElement = candidates[0].GetProperty("content");
                    var parts = contentElement.GetProperty("parts");
                    if (parts.GetArrayLength() > 0)
                    {
                        var text = parts[0].GetProperty("text").GetString();
                        if (!string.IsNullOrEmpty(text))
                        {
                            return text;
                        }
                    }
                }

                // Check for error in response
                if (responseJson.RootElement.TryGetProperty("error", out var errorResponse))
                {
                    var errorMessage = errorResponse.TryGetProperty("message", out var msg) ? msg.GetString() : "Unknown error";
                    _logger.LogError("Gemini API error: {Error}", errorMessage);
                    return "Lỗi từ Gemini API. Vui lòng thử lại sau.";
                }

                return "Xin lỗi, tôi không thể tạo phản hồi lúc này.";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error when calling Gemini API");
                return "Lỗi kết nối đến Gemini API. Vui lòng thử lại sau.";
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON parsing error from Gemini API");
                return "Lỗi xử lý phản hồi từ server. Vui lòng thử lại sau.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GeminiService");
                return "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại sau.";
            }
        }
    }
}

