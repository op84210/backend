using ChatBot_Demo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpClient(); // 為 Ollama 服務添加 HttpClient

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 根據配置選擇 ChatBot 服務
var chatServiceType = builder.Configuration["ChatService:Type"]?.ToLower() ?? "local";

switch (chatServiceType)
{
    case "openai":
        builder.Services.AddScoped<IChatService, OpenAIChatService>();
        break;
    case "ollama":
        builder.Services.AddScoped<IChatService, OllamaChatService>();
        break;
    case "mock":
        builder.Services.AddScoped<IChatService, MockChatService>();
        break;
    case "local":
    default:
        builder.Services.AddScoped<IChatService, LocalAIChatService>();
        break;
}

// 新增 CORS 支援
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 啟用 CORS
app.UseCors("AllowAll");

// 使用 Controllers
app.MapControllers();

app.Run();
