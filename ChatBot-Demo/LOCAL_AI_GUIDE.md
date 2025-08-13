# 🤖 本地模型整合指南

您的 ChatBot API 現在支援多種 AI 服務！

---

## 🔧 **服務類型選項**

### 1. **Local AI** (預設，推薦)
- ✅ **無需額外安裝**
- ✅ **不需要 API Key**
- ✅ **完全離線運作**
- ✅ **智慧回應系統**

```json
"ChatService": {
  "Type": "local"
}
```

### 2. **Ollama** (本地大型語言模型)
- 🔥 **高品質 AI 回應**
- 🔒 **完全私人，資料不外傳**
- 💾 **需要安裝 Ollama**

```json
"ChatService": {
  "Type": "ollama"
}
```

### 3. **Mock Service** (開發測試)
- 🧪 **適合測試和開發**
- ⚡ **回應快速**

```json
"ChatService": {
  "Type": "mock"
}
```

### 4. **OpenAI** (雲端服務)
- 🌐 **最先進的 AI**
- 💰 **需要付費 API**

```json
"ChatService": {
  "Type": "openai"
}
```

---

## 🚀 **快速開始 - Local AI**

**目前設定**：已經配置為使用本地 AI，立即可用！

### 建置並啟動
```powershell
# 終端機 1: 啟動 API
cd "c:\Users\kwlin\Desktop\ideas\ChatBot-Demo\backend\ChatBot-Demo"
dotnet run
```

### 測試本地 AI
```powershell
# 終端機 2: 測試
$body = @{
    message = "你好，你是本地 AI 嗎？"
    userId = "local-test"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
```

---

## 🦙 **使用 Ollama（進階選項）**

### 安裝 Ollama
1. 下載：https://ollama.ai/
2. 安裝後執行：
   ```bash
   ollama pull llama3.2
   ollama serve
   ```

### 切換到 Ollama
修改 `appsettings.Development.json`：
```json
"ChatService": {
  "Type": "ollama"
}
```

### 測試 Ollama
```powershell
$body = @{
    message = "請用繁體中文介紹你自己"
    userId = "ollama-test"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
```

---

## 🔀 **切換服務類型**

只需修改 `appsettings.Development.json` 中的 `ChatService:Type`：

- `"local"` - 本地智慧 AI
- `"ollama"` - Ollama 大型模型  
- `"mock"` - 模擬測試服務
- `"openai"` - OpenAI API

重新啟動 API 即可生效！

---

## 💡 **本地 AI 特色功能**

### 智慧回應類別
- 🤝 **問候語識別**：自動識別打招呼
- 🌤️ **天氣查詢**：友善提醒使用專業服務
- 💻 **程式開發**：提供技術建議和概念
- 🧮 **數學問題**：協助數學概念理解
- 🔬 **科技討論**：分享科技趨勢和原理
- ❓ **幫助說明**：解釋功能和使用方式

### 範例對話
```
用戶：你好！
AI：你好！我是本地 AI 助手，很高興為您服務！

用戶：請教一下 C# 程式設計
AI：關於程式開發，我可以提供一些基本建議和概念說明...
C# 是微軟開發的強型別程式語言，特別適合開發 Windows 應用程式和 Web API。

用戶：謝謝
AI：不客氣！很高興能夠協助您。如果還有其他問題，隨時都可以問我！😊
```

---

## 📊 **效能比較**

| 服務類型 | 回應速度 | AI 品質 | 隱私性 | 成本 | 安裝難度 |
|---------|---------|---------|--------|------|----------|
| Local AI | ⚡⚡⚡ | ⭐⭐⭐ | 🔒🔒🔒 | 免費 | 無 |
| Ollama | ⚡⚡ | ⭐⭐⭐⭐⭐ | 🔒🔒🔒 | 免費 | 中等 |
| Mock | ⚡⚡⚡ | ⭐ | 🔒🔒🔒 | 免費 | 無 |
| OpenAI | ⚡⚡ | ⭐⭐⭐⭐⭐ | ⭐ | 付費 | 無 |

---

## 🎯 **推薦使用方式**

1. **開發測試**：使用 Local AI 或 Mock
2. **原型展示**：使用 Local AI
3. **高品質對話**：使用 Ollama
4. **生產環境**：根據需求選擇 Ollama 或 OpenAI

---

現在您可以完全使用本地模型，不依賴任何外部 API！🎉
