using ChatBot_Demo.Models;
using ChatBot_Demo.Services;

namespace ChatBot_Demo.Services;

public class MockChatService : IChatService
{
    private readonly ILogger<MockChatService> _logger;
    private readonly List<string> _responses;

    public MockChatService(ILogger<MockChatService> logger)
    {
        _logger = logger;
        _responses = new List<string>
        {
            "你好！我是一個模擬的聊天機器人。很高興認識你！",
            "這是一個測試回應，用來驗證 API 功能是否正常運作。",
            "我可以回應各種問題，雖然我是模擬版本，但功能完整！",
            "感謝你測試這個 ChatBot API！一切運作正常。",
            "這個 API 已經成功建立並可以處理聊天請求了。"
        };
    }

    public async Task<ChatResponse> SendMessageAsync(string message, string? userId = null)
    {
        try
        {
            _logger.LogInformation("Mock ChatService received message: {Message} from user: {UserId}", 
                message, userId ?? "anonymous");

            // 模擬處理時間
            await Task.Delay(500);

            // 根據訊息內容選擇不同的回應
            string reply = GenerateResponse(message);

            _logger.LogInformation("Mock ChatService generated response: {Reply}", reply);

            return new ChatResponse
            {
                Message = reply,
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in MockChatService");
            
            return new ChatResponse
            {
                Message = "模擬服務發生錯誤，請稍後再試。",
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                Error = ex.Message
            };
        }
    }

    private string GenerateResponse(string message)
    {
        var lowerMessage = message.ToLower();

        // 根據關鍵字產生對應回應
        if (lowerMessage.Contains("你好") || lowerMessage.Contains("hello") || lowerMessage.Contains("hi"))
            return "你好！我是 ChatBot API 的模擬服務。很高興見到你！😊";

        if (lowerMessage.Contains("天氣"))
            return "我是模擬服務，無法提供即時天氣資訊，但 API 功能運作正常！☀️";

        if (lowerMessage.Contains("程式") || lowerMessage.Contains("code"))
            return "雖然我是模擬版本，但我可以告訴你這個 ChatBot API 使用 ASP.NET Core 和 C# 建立！💻";

        if (lowerMessage.Contains("測試") || lowerMessage.Contains("test"))
            return "✅ 測試成功！API 正常運作，可以接收和回應訊息。";

        if (lowerMessage.Contains("謝謝") || lowerMessage.Contains("thank"))
            return "不客氣！很高興能幫助測試這個 ChatBot API！🙏";

        // 預設回應
        var random = new Random();
        var responseIndex = random.Next(_responses.Count);
        return _responses[responseIndex] + $" (回應時間: {DateTime.Now:HH:mm:ss})";
    }
}
