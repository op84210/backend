# ChatBot Demo API

這是一個使用 ASP.NET Core 和 OpenAI API 建立的聊天機器人 API。

## 功能

- `/api/chat` - 主要的聊天 endpoint
- `/api/chat/test` - API 測試 endpoint
- 整合 OpenAI GPT-3.5-turbo 模型
- 支援 CORS 跨域請求
- 完整的錯誤處理和日誌記錄

## 設定

### 1. OpenAI API Key

在使用前，請先設定您的 OpenAI API Key：

**方法一：修改 appsettings.json**
```json
{
  "OpenAI": {
    "ApiKey": "sk-your-actual-openai-api-key-here"
  }
}
```

**方法二：使用環境變數**
```bash
set OpenAI__ApiKey=sk-your-actual-openai-api-key-here
```

### 2. 執行專案

```bash
dotnet run
```

預設會在 `https://localhost:5001` 和 `http://localhost:5000` 啟動。

## API 使用方式

### 測試 API 是否運作
```bash
GET /api/chat/test
```

### 傳送聊天訊息
```bash
POST /api/chat
Content-Type: application/json

{
  "message": "你好，請介紹一下你自己",
  "userId": "user123"  // 可選
}
```

### 回應格式
```json
{
  "message": "你好！我是一個友善的聊天機器人助手...",
  "timestamp": "2025-08-13T10:30:00.000Z",
  "isSuccess": true,
  "error": null
}
```

## 測試範例

### 使用 curl
```bash
# 測試 API
curl -X GET https://localhost:5001/api/chat/test

# 傳送聊天訊息
curl -X POST https://localhost:5001/api/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "你好，今天天氣如何？", "userId": "test-user"}'
```

### 使用 PowerShell
```powershell
# 測試 API
Invoke-RestMethod -Uri "https://localhost:5001/api/chat/test" -Method Get

# 傳送聊天訊息
$body = @{
    message = "你好，請告訴我一個笑話"
    userId = "test-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/chat" -Method Post -Body $body -ContentType "application/json"
```

## 注意事項

1. **API Key 安全性**：請勿將真實的 OpenAI API Key 提交到版本控制系統
2. **API 費用**：使用 OpenAI API 會產生費用，請注意用量
3. **錯誤處理**：API 包含完整的錯誤處理機制，會回傳適當的錯誤訊息

## 開發

### 專案結構
```
ChatBot-Demo/
├── Controllers/
│   └── ChatController.cs      # API 控制器
├── Models/
│   ├── ChatRequest.cs         # 請求模型
│   └── ChatResponse.cs        # 回應模型
├── Services/
│   ├── IChatService.cs        # 服務介面
│   └── OpenAIChatService.cs   # OpenAI 服務實作
└── Program.cs                 # 主程式進入點
```

### 擴充功能建議
- 新增使用者身份驗證
- 實作聊天記錄儲存
- 新增多輪對話支援
- 整合其他 AI 模型
