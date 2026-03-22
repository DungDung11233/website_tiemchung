using Microsoft.AspNetCore.Mvc;
using DoAnChuyenNganh.Services;

namespace DoAnChuyenNganh.Controllers
{
    public class ChatbotController : Controller
    {
        private readonly IGeminiService _geminiService;
        private readonly IChatbotContextService _contextService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(IGeminiService geminiService, IChatbotContextService contextService, ILogger<ChatbotController> logger)
        {
            _geminiService = geminiService;
            _contextService = contextService;
            _logger = logger;
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return Json(new { success = false, message = "Vui lòng nhập tin nhắn." });
                }

                // Lấy conversation history từ session
                var conversationHistory = HttpContext.Session.GetString("ChatbotHistory") ?? "";

                // Lấy userId nếu user đã đăng nhập
                var userId = User?.Identity?.IsAuthenticated == true ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null;

                // Lấy context từ database dựa trên câu hỏi
                var databaseContext = await _contextService.GetContextAsync(request.Message, userId);

                // Gửi message đến Gemini API với database context
                var response = await _geminiService.SendMessageAsync(request.Message, conversationHistory, databaseContext);

                // Cập nhật conversation history
                var updatedHistory = string.IsNullOrEmpty(conversationHistory)
                    ? $"Người dùng: {request.Message}\nTrợ lý AI: {response}"
                    : $"{conversationHistory}\nNgười dùng: {request.Message}\nTrợ lý AI: {response}";

                // Giới hạn lịch sử để tránh quá dài (chỉ giữ 10 tin nhắn gần nhất)
                var historyLines = updatedHistory.Split('\n').ToList();
                if (historyLines.Count > 20) // 10 cặp Q&A = 20 dòng
                {
                    historyLines = historyLines.Skip(historyLines.Count - 20).ToList();
                    updatedHistory = string.Join("\n", historyLines);
                }

                HttpContext.Session.SetString("ChatbotHistory", updatedHistory);

                return Json(new { success = true, message = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to chatbot");
                return Json(new { success = false, message = "Đã xảy ra lỗi khi xử lý tin nhắn. Vui lòng thử lại sau." });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult ClearChat()
        {
            try
            {
                HttpContext.Session.Remove("ChatbotHistory");
                return Json(new { success = true, message = "Đã xóa lịch sử trò chuyện." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing chat history");
                return Json(new { success = false, message = "Đã xảy ra lỗi khi xóa lịch sử." });
            }
        }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}

