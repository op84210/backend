using ChatBot_Demo.Models;

namespace ChatBot_Demo.Services;

public interface IChatService
{
    Task<ChatResponse> SendMessageAsync(string message, string? userId = null);
}
