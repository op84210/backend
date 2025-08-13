# ChatBot API 測試指南

## 🚀 API 已啟動
- **基礎 URL**: `http://localhost:5146`
- **狀態**: 正在運行中

---

## 📋 使用 POSTMAN 測試

### 1. 測試 API 基本功能

**請求設定:**
- **Method**: `GET`
- **URL**: `http://localhost:5146/api/chat/test`
- **Headers**: 無需設定

**預期回應:**
```json
{
  "message": "ChatBot API is running!",
  "timestamp": "2025-08-13T..."
}
```

### 2. 測試聊天功能

**請求設定:**
- **Method**: `POST`
- **URL**: `http://localhost:5146/api/chat`
- **Headers**: 
  - `Content-Type`: `application/json`
- **Body (raw JSON)**:
```json
{
  "message": "你好，請介紹一下你自己",
  "userId": "test-user"
}
```

**預期回應:**
```json
{
  "message": "你好！我是一個友善的聊天機器人助手，很高興認識你...",
  "timestamp": "2025-08-13T10:30:00.000Z",
  "isSuccess": true,
  "error": null
}
```

---

## 💻 使用 PowerShell 測試

### 1. 基本測試
```powershell
Invoke-RestMethod -Uri "http://localhost:5146/api/chat/test" -Method Get
```

### 2. 聊天測試
```powershell
$headers = @{ "Content-Type" = "application/json" }
$body = @{
    message = "你好，今天天氣如何？"
    userId = "test-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
```

---

## 🌐 使用 cURL 測試 (如果有安裝)

### 1. 基本測試
```bash
curl -X GET http://localhost:5146/api/chat/test
```

### 2. 聊天測試
```bash
curl -X POST http://localhost:5146/api/chat \
  -H "Content-Type: application/json" \
  -d "{\"message\": \"你好，請告訴我一個笑話\", \"userId\": \"test-user\"}"
```

---

## 📝 POSTMAN Collection 範例

您可以建立一個 POSTMAN Collection 來儲存這些測試：

### Collection: ChatBot API Tests

#### Request 1: Health Check
- **Name**: Health Check
- **Method**: GET
- **URL**: `{{baseUrl}}/api/chat/test`
- **Variable**: `baseUrl` = `http://localhost:5146`

#### Request 2: Send Chat Message
- **Name**: Send Chat Message  
- **Method**: POST
- **URL**: `{{baseUrl}}/api/chat`
- **Headers**: `Content-Type: application/json`
- **Body**:
```json
{
  "message": "{{chatMessage}}",
  "userId": "{{userId}}"
}
```
- **Variables**: 
  - `chatMessage` = `你好，請介紹一下你自己`
  - `userId` = `test-user`

---

## 🧪 測試案例建議

### 基本功能測試
1. ✅ API 健康檢查
2. ✅ 簡單聊天訊息
3. ✅ 中文聊天訊息
4. ✅ 長訊息處理

### 邊界條件測試
1. 空白訊息
2. 過長訊息
3. 特殊字符
4. 無 userId 的請求

### 錯誤處理測試
1. 無效的 JSON 格式
2. 缺少必要欄位
3. 網路連線問題

---

## 📊 回應狀態碼說明

- **200 OK**: 請求成功
- **400 Bad Request**: 請求格式錯誤（如空白訊息）
- **500 Internal Server Error**: 伺服器錯誤（如 OpenAI API 問題）

---

## 🔧 故障排除

如果遇到問題：
1. 確認 API 正在運行（檢查 `http://localhost:5146/api/chat/test`）
2. 檢查 OpenAI API Key 是否正確設定
3. 查看控制台輸出的錯誤訊息
4. 確認請求的 JSON 格式正確
