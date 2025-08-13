# ChatBot API 測試指令

## 啟動 API
```powershell
cd "c:\Users\kwlin\Desktop\ideas\ChatBot-Demo\backend\ChatBot-Demo"
dotnet run
```

## 測試指令（在另一個 PowerShell 視窗執行）

### 1. 測試 API 基本功能
```powershell
Invoke-RestMethod -Uri "http://localhost:5146/api/chat/test" -Method Get
```

### 2. 傳送聊天訊息（需要先設定 OpenAI API Key）
```powershell
$headers = @{ "Content-Type" = "application/json" }
$body = @{
    message = "你好，請介紹一下你自己"
    userId = "test-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
```

## 設定 OpenAI API Key

**重要**：使用前請先設定您的 OpenAI API Key

### 方法一：修改 appsettings.Development.json
將檔案中的 `"your-openai-api-key-here"` 替換為您實際的 API Key

### 方法二：使用環境變數
```powershell
$env:OpenAI__ApiKey = "sk-your-actual-openai-api-key-here"
dotnet run
```

## 如果沒有 OpenAI API Key

API 仍然可以測試基本功能（/api/chat/test），但 /api/chat endpoint 需要有效的 API Key 才能正常運作。
