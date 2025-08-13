using ChatBot_Demo.Models;
using ChatBot_Demo.Services;

namespace ChatBot_Demo.Services;

public class LocalAIChatService : IChatService
{
    private readonly ILogger<LocalAIChatService> _logger;
    private readonly Dictionary<string, List<string>> _responseTemplates;
    private readonly List<string> _generalResponses;
    private readonly Random _random;

    public LocalAIChatService(ILogger<LocalAIChatService> logger)
    {
        _logger = logger;
        _random = new Random();
        
        // 建立回應模板庫
        _responseTemplates = new Dictionary<string, List<string>>
        {
            ["greeting"] = new List<string>
            {
                "你好！我是本地 AI 助手，很高興為您服務！",
                "嗨！歡迎使用本地 ChatBot，有什麼可以幫您的嗎？",
                "您好！我是運行在本地的智慧助手，請問需要什麼協助？"
            },
            ["weather"] = new List<string>
            {
                "我是本地 AI，無法獲取即時天氣資訊，建議您查看氣象局網站或手機天氣 App。",
                "抱歉，作為本地模型，我無法提供即時天氣數據，請使用專業的天氣服務。",
                "我沒有連接外部 API，無法查詢天氣資訊，建議您使用其他天氣應用程式。"
            },
            ["programming"] = new List<string>
            {
                "關於程式開發，我可以提供一些基本建議和概念說明。您想了解哪種程式語言或技術？",
                "程式設計是個有趣的領域！我可以分享一些基礎概念，請具體說明您的問題。",
                "我對程式開發有一定了解，可以討論演算法、資料結構或程式設計模式等主題。"
            },
            ["math"] = new List<string>
            {
                "數學問題我很樂意協助！請描述具體的數學概念或問題。",
                "我可以幫忙解釋數學概念或協助解題思路，請詳細說明您的問題。",
                "數學是邏輯思維的體現，我可以嘗試協助您理解相關概念。"
            },
            ["technology"] = new List<string>
            {
                "科技發展日新月異，我可以分享一些基本的技術概念和趨勢。",
                "關於科技話題，我可以從基本原理角度來討論，請具體說明您感興趣的領域。",
                "我對各種技術領域都有基本了解，歡迎討論 AI、雲端、區塊鏈等主題。"
            },
            ["help"] = new List<string>
            {
                "我是本地運行的 AI 助手，可以回答一般性問題、討論技術話題、協助程式開發等。有什麼需要幫忙的嗎？",
                "我的功能包括：回答問題、技術討論、程式協助、概念解釋等。請告訴我您需要什麼協助！",
                "作為本地 AI，我可以進行對話、解答疑問、提供建議。請隨時告訉我您的需求！"
            }
        };

        _generalResponses = new List<string>
        {
            "這是個有趣的話題，我來嘗試回答您的問題。",
            "根據我的理解，讓我為您提供一些想法。",
            "我會盡力協助您，請容我分享一些相關的觀點。",
            "這個問題很好，讓我從幾個角度來分析。",
            "謝謝您的提問，我來提供一些可能有用的資訊。"
        };
    }

    public async Task<ChatResponse> SendMessageAsync(string message, string? userId = null)
    {
        try
        {
            _logger.LogInformation("Local AI processing message: {Message} from user: {UserId}", 
                message, userId ?? "anonymous");

            // 模擬處理時間
            await Task.Delay(_random.Next(500, 1500));

            var response = GenerateIntelligentResponse(message);

            _logger.LogInformation("Local AI generated response: {Reply}", response);

            return new ChatResponse
            {
                Message = response,
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred in LocalAIChatService");
            
            return new ChatResponse
            {
                Message = "本地 AI 處理時發生錯誤，請稍後再試。",
                Timestamp = DateTime.UtcNow,
                IsSuccess = false,
                Error = ex.Message
            };
        }
    }

    private string GenerateIntelligentResponse(string message)
    {
        var lowerMessage = message.ToLower();

        // 問候語檢測
        if (ContainsAny(lowerMessage, new[] { "你好", "hello", "hi", "嗨", "您好", "早安", "午安", "晚安" }))
        {
            return GetRandomResponse("greeting");
        }

        // 天氣查詢
        if (ContainsAny(lowerMessage, new[] { "天氣", "weather", "溫度", "下雨", "晴天", "陰天" }))
        {
            return GetRandomResponse("weather");
        }

        // 程式開發相關
        if (ContainsAny(lowerMessage, new[] { "程式", "code", "coding", "programming", "開發", "c#", "python", "javascript", "java", "演算法", "algorithm" }))
        {
            return GetRandomResponse("programming") + "\n\n具體來說，" + GenerateSpecificProgrammingResponse(message);
        }

        // 數學相關
        if (ContainsAny(lowerMessage, new[] { "數學", "math", "計算", "公式", "方程式", "幾何", "代數", "微積分" }))
        {
            return GetRandomResponse("math") + "\n\n" + GenerateMathResponse(message);
        }

        // 科技相關
        if (ContainsAny(lowerMessage, new[] { "ai", "人工智慧", "機器學習", "深度學習", "區塊鏈", "雲端", "cloud", "iot", "5g" }))
        {
            return GetRandomResponse("technology") + "\n\n" + GenerateTechResponse(message);
        }

        // 幫助請求
        if (ContainsAny(lowerMessage, new[] { "幫助", "help", "功能", "可以做什麼", "怎麼用", "說明" }))
        {
            return GetRandomResponse("help");
        }

        // 感謝
        if (ContainsAny(lowerMessage, new[] { "謝謝", "thanks", "thank you", "感謝" }))
        {
            return "不客氣！很高興能夠協助您。如果還有其他問題，隨時都可以問我！😊";
        }

        // 一般性回應
        return GetRandomResponse("general") + "\n\n" + GenerateContextualResponse(message);
    }

    private bool ContainsAny(string text, string[] keywords)
    {
        return keywords.Any(keyword => text.Contains(keyword));
    }

    private string GetRandomResponse(string category)
    {
        if (category == "general")
        {
            return _generalResponses[_random.Next(_generalResponses.Count)];
        }

        if (_responseTemplates.ContainsKey(category))
        {
            var responses = _responseTemplates[category];
            return responses[_random.Next(responses.Count)];
        }

        return _generalResponses[_random.Next(_generalResponses.Count)];
    }

    private string GenerateSpecificProgrammingResponse(string message)
    {
        if (message.ToLower().Contains("c#"))
            return "C# 是微軟開發的強型別程式語言，特別適合開發 Windows 應用程式和 Web API。";
        if (message.ToLower().Contains("python"))
            return "Python 是一種簡潔易學的程式語言，廣泛用於資料分析、AI 和 Web 開發。";
        if (message.ToLower().Contains("javascript"))
            return "JavaScript 是網頁開發的核心語言，現在也用於後端開發（Node.js）。";
        
        return "每種程式語言都有其特色和適用場景，選擇時要考慮專案需求和團隊技能。";
    }

    private string GenerateMathResponse(string message)
    {
        if (message.Contains("微積分"))
            return "微積分是研究變化率和累積的數學分支，包括導數和積分兩大概念。";
        if (message.Contains("代數"))
            return "代數處理符號和數字的關係，是數學的基礎分支之一。";
        
        return "數學是邏輯思維的訓練，每個概念都建立在前面的基礎之上。";
    }

    private string GenerateTechResponse(string message)
    {
        if (message.ToLower().Contains("ai"))
            return "AI 技術正在快速發展，從機器學習到深度學習，正在改變各行各業。";
        if (message.ToLower().Contains("區塊鏈"))
            return "區塊鏈是分散式帳本技術，提供透明、不可篡改的資料記錄方式。";
        
        return "科技發展影響著我們的生活方式，重要的是理解其原理和應用場景。";
    }

    private string GenerateContextualResponse(string message)
    {
        var responseOptions = new[]
        {
            $"關於「{GetKeyPhrase(message)}」，這是個值得深入探討的話題。",
            $"針對您提到的內容，我認為可以從幾個角度來看待。",
            $"您的問題讓我想到相關的一些概念和應用。",
            $"這個話題很有意思，讓我分享一些我的理解。"
        };

        return responseOptions[_random.Next(responseOptions.Length)];
    }

    private string GetKeyPhrase(string message)
    {
        // 提取訊息中的關鍵詞組
        var words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 2 ? string.Join(" ", words.Take(3)) : message.Length > 10 ? message.Substring(0, 10) + "..." : message;
    }
}
