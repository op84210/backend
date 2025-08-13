using ChatBot_Demo.Models;
using ChatBot_Demo.Services;
using OpenAI.Chat;

namespace ChatBot_Demo.Services;

public class OpenAIChatService : IChatService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<OpenAIChatService> _logger;

    public OpenAIChatService(IConfiguration configuration, ILogger<OpenAIChatService> logger)
    {
        _logger = logger;
        var apiKey = configuration["OpenAI:ApiKey"];
        
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("OpenAI API Key is not configured");
        }

        _chatClient = new ChatClient("gpt-3.5-turbo", apiKey);
    }

    public async Task<ChatResponse> SendMessageAsync(string message, string? userId = null)
    {
        try
        {
            _logger.LogInformation("Sending message to OpenAI: {Message}", message);

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("你是一個友善的聊天機器人助手，請用繁體中文回應。"),
                new UserChatMessage(message)
            };

            var response = await _chatClient.CompleteChatAsync(messages);
            
            var reply = response.Value.Content[0].Text;
            
            _logger.LogInformation("Received response from OpenAI: {Reply}", reply);

            return new ChatResponse
            {
                Message = reply,
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while calling OpenAI API");
            
            return new ChatResponse
            {
                Message = "抱歉，目前無法處理您的請求。請稍後再試。",
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                Error = ex.Message
            };
        }
    }
}
