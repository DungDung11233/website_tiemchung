namespace DoAnChuyenNganh.Services
{
    public interface IGeminiService
    {
        Task<string> SendMessageAsync(string message, string? conversationHistory = null, string? databaseContext = null);
    }
}

