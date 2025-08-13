# 🚀 ChatBot API PowerShell 測試指令

## 📋 前置準備
確保 API 正在運行：`http://localhost:5146`

---

## 🔍 測試 1: API 健康檢查

### 基本指令
```powershell
Invoke-RestMethod -Uri "http://localhost:5146/api/chat/test" -Method Get
```

### 預期輸出
```
message   : ChatBot API is running!
timestamp : 8/13/2025 10:30:00 AM
```

---

## 💬 測試 2: 基本聊天功能

### 基本指令
```powershell
# 建立請求內容
$chatBody = @{
    message = "你好，請介紹一下你自己"
    userId = "test-user"
} | ConvertTo-Json

# 發送請求
Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $chatBody -ContentType "application/json"
```

### 預期輸出
```
message   : 你好！我是一個友善的聊天機器人助手，很高興認識你...
timestamp : 8/13/2025 10:30:15 AM
isSuccess : True
error     : 
```

---

## 🧪 測試 3: 各種聊天場景

### 天氣詢問
```powershell
$weatherBody = @{
    message = "今天台北的天氣如何？"
    userId = "weather-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $weatherBody -ContentType "application/json"
```

### 程式問題
```powershell
$codeBody = @{
    message = "請用 C# 寫一個 Hello World 程式"
    userId = "developer-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $codeBody -ContentType "application/json"
```

### 一般對話
```powershell
$generalBody = @{
    message = "請告訴我一個有趣的笑話"
    userId = "funny-user"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $generalBody -ContentType "application/json"
```

### 沒有 userId 的請求
```powershell
$noUserBody = @{
    message = "這是一個匿名使用者的訊息"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $noUserBody -ContentType "application/json"
```

---

## ❌ 測試 4: 錯誤處理

### 空白訊息測試
```powershell
$emptyBody = @{
    message = ""
    userId = "error-test"
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $emptyBody -ContentType "application/json"
} catch {
    Write-Host "錯誤回應：$($_.Exception.Message)" -ForegroundColor Red
}
```

### 預期錯誤輸出
```
message   : 訊息內容不能為空
timestamp : 8/13/2025 10:30:30 AM
isSuccess : False
error     : Empty message
```

---

## 🔧 測試 5: 完整的錯誤處理測試

### 無效的 JSON 格式
```powershell
try {
    Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body "invalid json" -ContentType "application/json"
} catch {
    Write-Host "JSON 格式錯誤：$($_.Exception.Message)" -ForegroundColor Yellow
}
```

### 缺少 Content-Type
```powershell
$testBody = @{
    message = "測試沒有 Content-Type 的請求"
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $testBody
} catch {
    Write-Host "Content-Type 錯誤：$($_.Exception.Message)" -ForegroundColor Yellow
}
```

---

## 📊 測試 6: 批次測試腳本

### 完整測試腳本
```powershell
# 設定基本參數
$baseUrl = "http://localhost:5146"
$testResults = @()

Write-Host "🚀 開始 ChatBot API 測試..." -ForegroundColor Green

# 測試 1: 健康檢查
Write-Host "`n1️⃣ 測試健康檢查..." -ForegroundColor Cyan
try {
    $healthCheck = Invoke-RestMethod -Uri "$baseUrl/api/chat/test" -Method Get
    Write-Host "✅ 健康檢查通過: $($healthCheck.message)" -ForegroundColor Green
    $testResults += "健康檢查: 通過"
} catch {
    Write-Host "❌ 健康檢查失敗: $($_.Exception.Message)" -ForegroundColor Red
    $testResults += "健康檢查: 失敗"
}

# 測試 2: 基本聊天
Write-Host "`n2️⃣ 測試基本聊天..." -ForegroundColor Cyan
try {
    $chatBody = @{
        message = "你好，這是一個測試訊息"
        userId = "test-user-$(Get-Date -Format 'HHmmss')"
    } | ConvertTo-Json
    
    $chatResponse = Invoke-RestMethod -Uri "$baseUrl/api/chat" -Method Post -Body $chatBody -ContentType "application/json"
    Write-Host "✅ 聊天測試通過，回應長度: $($chatResponse.message.Length) 字元" -ForegroundColor Green
    $testResults += "聊天功能: 通過"
} catch {
    Write-Host "❌ 聊天測試失敗: $($_.Exception.Message)" -ForegroundColor Red
    $testResults += "聊天功能: 失敗"
}

# 測試 3: 錯誤處理
Write-Host "`n3️⃣ 測試錯誤處理..." -ForegroundColor Cyan
try {
    $errorBody = @{
        message = ""
        userId = "error-test"
    } | ConvertTo-Json
    
    $errorResponse = Invoke-RestMethod -Uri "$baseUrl/api/chat" -Method Post -Body $errorBody -ContentType "application/json"
    if ($errorResponse.isSuccess -eq $false) {
        Write-Host "✅ 錯誤處理正確: $($errorResponse.message)" -ForegroundColor Green
        $testResults += "錯誤處理: 通過"
    }
} catch {
    Write-Host "⚠️ 錯誤處理測試異常: $($_.Exception.Message)" -ForegroundColor Yellow
    $testResults += "錯誤處理: 異常"
}

# 顯示測試結果摘要
Write-Host "`n📊 測試結果摘要:" -ForegroundColor Yellow
$testResults | ForEach-Object { Write-Host "   - $_" }
Write-Host "`n🎉 測試完成！" -ForegroundColor Green
```

---

## 🎯 快速測試指令 (一行執行)

### 健康檢查
```powershell
Invoke-RestMethod "http://localhost:5146/api/chat/test"
```

### 快速聊天
```powershell
Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body '{"message":"你好","userId":"quick-test"}' -ContentType "application/json"
```

### 測試回應時間
```powershell
Measure-Command { Invoke-RestMethod "http://localhost:5146/api/chat/test" }
```

---

## 💡 使用技巧

1. **使用變數儲存回應**：
   ```powershell
   $response = Invoke-RestMethod "http://localhost:5146/api/chat/test"
   $response.message
   ```

2. **格式化輸出**：
   ```powershell
   $response | Format-List
   $response | ConvertTo-Json -Depth 2
   ```

3. **批次測試**：
   ```powershell
   1..5 | ForEach-Object {
       $body = @{ message = "測試訊息 $_"; userId = "user$_" } | ConvertTo-Json
       Invoke-RestMethod -Uri "http://localhost:5146/api/chat" -Method Post -Body $body -ContentType "application/json"
   }
   ```

---

現在您可以直接複製這些指令來測試您的 ChatBot API！🚀
