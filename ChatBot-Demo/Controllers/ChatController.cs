using ChatBot_Demo.Models;
using ChatBot_Demo.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatBot_Demo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IChatService chatService, ILogger<ChatController> logger)
    {
        _chatService = chatService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new ChatResponse
            {
                Message = "訊息內容不能為空",
                IsSuccess = false,
                Error = "Empty message"
            });
        }

        try
        {
            _logger.LogInformation("Received chat request: {Message} from user: {UserId}", 
                request.Message, request.UserId ?? "anonymous");

            var response = await _chatService.SendMessageAsync(request.Message, request.UserId);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            
            return StatusCode(500, new ChatResponse
            {
                Message = "伺服器發生錯誤，請稍後再試",
                IsSuccess = false,
                Error = ex.Message
            });
        }
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "ChatBot API is running!", timestamp = DateTime.UtcNow });
    }
}
