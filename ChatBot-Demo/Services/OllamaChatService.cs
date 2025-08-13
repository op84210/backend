using ChatBot_Demo.Models;
using ChatBot_Demo.Services;
using System.Text;
using System.Text.Json;

namespace ChatBot_Demo.Services;

public class OllamaChatService : IChatService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaChatService> _logger;
    private readonly string _ollamaBaseUrl;
    private readonly string _modelName;

    public OllamaChatService(IConfiguration configuration, ILogger<OllamaChatService> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _ollamaBaseUrl = configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
        _modelName = configuration["Ollama:ModelName"] ?? "llama3.2";
        
        _httpClient.Timeout = TimeSpan.FromMinutes(5); // 本地模型可能需要較長時間
    }

    public async Task<ChatResponse> SendMessageAsync(string message, string? userId = null)
    {
        try
        {
            _logger.LogInformation("Sending message to Ollama: {Message}", message);

            var requestBody = new
            {
                model = _modelName,
                prompt = $"你是一個友善的繁體中文助手。請用繁體中文回答以下問題：\n\n{message}",
                stream = false
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_ollamaBaseUrl}/api/generate", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Ollama API error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                
                return new ChatResponse
                {
                    Message = "本地模型服務暫時無法使用，請確認 Ollama 是否正在運行。",
                    Timestamp = DateTime.UtcNow,
                    IsSuccess = false,
                    Error = $"HTTP {response.StatusCode}: {errorContent}"
                };
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseContent);
            var responseText = document.RootElement.GetProperty("response").GetString() ?? "無回應";

            _logger.LogInformation("Received response from Ollama: {Reply}", responseText);

            return new ChatResponse
            {
                Message = responseText,
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Ollama request timeout");
            return new ChatResponse
            {
                Message = "本地模型回應超時，請稍後再試。",
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                Error = "Timeout"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while calling Ollama API");
            
            return new ChatResponse
            {
                Message = "本地模型發生錯誤，請檢查 Ollama 服務狀態。",
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                Error = ex.Message
            };
        }
    }
}
