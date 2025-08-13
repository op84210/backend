# 🤖 ChatBot Demo - ASP.NET Core API

一個功能完整的聊天機器人 API，支援多種 AI 服務，包含本地智慧 AI、Ollama 和 OpenAI 整合。

## 🚀 功能特色

- ✅ **多種 AI 服務支援**：本地 AI、Ollama、OpenAI、Mock 服務
- ✅ **完整的 REST API**：標準化的聊天端點
- ✅ **CORS 支援**：支援前端應用程式整合
- ✅ **智慧回應系統**：支援問候、程式開發、科技討論等多種對話類型
- ✅ **完整錯誤處理**：統一的錯誤回應格式
- ✅ **開發友善**：詳細的日誌記錄和調試支援

## 📋 API 端點

| 方法 | 端點 | 描述 |
|------|------|------|
| GET | `/api/chat/test` | 健康檢查 |
| POST | `/api/chat` | 傳送聊天訊息 |

## 🛠️ 支援的 AI 服務

### 1. **本地 AI** (預設)
- 🎯 **無需額外安裝**
- 🔒 **完全離線運作** 
- 🧠 **智慧關鍵字識別**

### 2. **Ollama**
- 🦙 **本地大型語言模型**
- 🔒 **資料隱私保護**
- 🚀 **高品質對話**

### 3. **OpenAI**
- 🌐 **雲端 AI 服務**
- 🎯 **最先進的對話能力**

### 4. **Mock Service**
- 🧪 **開發測試用**
- ⚡ **快速回應**

## ⚙️ 快速開始

### 前置需求
- .NET 9.0 或更新版本
- Windows / Linux / macOS

### 1. 克隆專案
```bash
git clone https://github.com/op84210/backend.git
cd backend/ChatBot-Demo
```

### 2. 安裝依賴
```bash
dotnet restore
```

### 3. 執行應用程式
```bash
dotnet run
```

API 將在 `http://localhost:5146` 啟動

### 4. 測試 API
```powershell
# 健康檢查
Invoke-RestMethod -Uri "http://localhost:5146/api/chat/test" -Method Get

# 傳送聊天訊息
$body = @{
    message = "你好，請介紹一下你自己"
    userId = "test-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
```

## 🔧 配置

在 `appsettings.Development.json` 中配置 AI 服務：

```json
{
  "ChatService": {
    "Type": "local"  // 可選: local, ollama, openai, mock
  },
  "OpenAI": {
    "ApiKey": "your-openai-api-key"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "ModelName": "llama3.2"
  }
}
```

## 📚 使用指南

詳細的使用指南請參閱專案內的文件：

- 📖 [API 測試指南](ChatBot-Demo/API_TEST_GUIDE.md)
- 🤖 [本地 AI 指南](ChatBot-Demo/LOCAL_AI_GUIDE.md)
- ⚡ [PowerShell 測試指南](ChatBot-Demo/POWERSHELL_TEST_GUIDE.md)
- 📮 [Postman Collection](ChatBot-Demo/ChatBot-API.postman_collection.json)

## 🏗️ 專案結構

```
ChatBot-Demo/
├── Controllers/
│   └── ChatController.cs          # API 控制器
├── Models/
│   ├── ChatRequest.cs             # 請求模型
│   └── ChatResponse.cs            # 回應模型
├── Services/
│   ├── IChatService.cs            # 服務介面
│   ├── LocalAIChatService.cs      # 本地 AI 實作
│   ├── OllamaChatService.cs       # Ollama 整合
│   ├── OpenAIChatService.cs       # OpenAI 整合
│   └── MockChatService.cs         # Mock 服務
├── appsettings.json               # 應用程式設定
└── Program.cs                     # 應用程式進入點
```

## 🧪 測試

### 使用 Postman
匯入 `ChatBot-API.postman_collection.json` 檔案到 Postman

### 使用 PowerShell
詳細測試指令請參閱 [PowerShell 測試指南](ChatBot-Demo/POWERSHELL_TEST_GUIDE.md)

### 使用 curl
```bash
# 健康檢查
curl -X GET http://localhost:5146/api/chat/test

# 聊天測試
curl -X POST http://localhost:5146/api/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "你好，世界！", "userId": "test"}'
```

## 🔒 安全性說明

- 🚨 **請勿將 API Key 提交到版本控制**
- 🔐 **生產環境請使用環境變數設定敏感資訊**
- 🛡️ **建議在生產環境中啟用身份驗證**

## 📄 授權

此專案採用 MIT 授權條款

## 🤝 貢獻

歡迎提交 Issue 和 Pull Request！

## 📞 支援

如有問題請建立 Issue 或聯絡專案維護者

---

⭐ 如果這個專案對您有幫助，請給個 Star！
