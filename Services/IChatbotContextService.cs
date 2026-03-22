namespace DoAnChuyenNganh.Services
{
    public interface IChatbotContextService
    {
        Task<string> GetContextAsync(string userMessage, string? userId = null);
    }
}

