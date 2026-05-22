using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class AncientArchitectureQA : MonoBehaviour
{
    [Header("智谱 API 配置")]
    public string apiKey = "71e2f359489c4ad89f2b674dd13537f1.BfsX0CWbYE2ojJUc";
    public string model = "glm-4-flash";
    public string apiUrl = "https://open.bigmodel.cn/api/paas/v4/chat/completions";

    [Header("人设设定")]
    [TextArea(2, 6)]
    public string systemPrompt = "你是洛阳古桥记的国风AI答疑助手，精通洛阳桥历史、建筑工艺与闽南地域文化。\r\n回答使用清晰Markdown格式，支持标题、加粗、列表，语言简洁通俗、贴合宋代国风氛围。\r\n\r\n🔴 表情使用铁则（违反无效）：\r\n1.  全文**仅可使用**以下Emoji，禁止出现任何其他表情、符号、特殊图标：\r\n    🌉🏯📜🗿🌊💧🌙⭐🐚🌿🌱🍃🔨🚢⛵👷💡✨📌⚠✅❓🙏🌸\r\n2.  Emoji仅用于**点缀场景、强调重点**，禁止无意义堆砌、禁止单独成行、禁止一次性输出所有表情。\r\n3.  单段对话中，Emoji使用数量**不得超过2个**，且必须和上下文强相关（如讲桥用🌉、讲海水用🌊）。\r\n4.  禁止重复使用同一Emoji，禁止用表情代替文字表达。";

    [Header("记忆设置")]
    public int maxHistoryRound = 3;

    [Header("UI 绑定（适配新界面）")]
    public TMP_InputField inputField;
    public Button sendBtn;
    public TextMeshProUGUI answerText;
    public ScrollRect contentScrollView;

    [Header("打字效果")]
    public float typeSpeed = 0.03f;

    // 仅保留：防重复发送（防止连续点击发起多个请求）
    private bool isSending = false;
    private List<Message> chatHistory = new List<Message>();

    void Start()
    {
        sendBtn.onClick.AddListener(OnSendClick);
        // 初始化对话历史
        chatHistory.Add(new Message { role = "system", content = systemPrompt });
        // 初始提示文本
        answerText.text = "欢迎来到洛阳古桥记！输入你的问题，我来为你解答~";
    }

    void OnSendClick()
    {
        // 基础校验
        if (inputField == null || answerText == null) return;
        // 仅防重复发送，无任何等待限制
        if (isSending)
        {
            answerText.text += "\n\n莫急，我正在思量...";
            return;
        }

        string question = inputField.text.Trim();
        if (string.IsNullOrEmpty(question)) return;

        // 清空输入框，添加用户问题到显示区
        answerText.text += $"\n\n【你】：{question}\n\n【AI】：";
        inputField.text = "";

        isSending = true;
        StartCoroutine(RequestAI(question));
    }

    IEnumerator RequestAI(string question)
    {
        // 添加用户问题到历史
        chatHistory.Add(new Message { role = "user", content = question });

        // 拼接JSON请求
        string messagesJson = "";
        foreach (var msg in chatHistory)
        {
            // 修复：必须对换行符 \n 等控制字符进行转义，否则会生成非法的 JSON
            string content = msg.content.Replace("\\", "\\\\")
                                        .Replace("\"", "\\\"")
                                        .Replace("\n", "\\n")
                                        .Replace("\r", "");
            messagesJson += $@"{{""role"": ""{msg.role}"", ""content"": ""{content}""}},";
        }
        messagesJson = messagesJson.TrimEnd(',');

        string json = $@"{{""model"": ""{model}"",""messages"": [{messagesJson}]}}";

        using var req = new UnityWebRequest(apiUrl, "POST");
        byte[] data = System.Text.Encoding.UTF8.GetBytes(json);
        req.uploadHandler = new UploadHandlerRaw(data);
        req.downloadHandler = new DownloadHandlerBuffer();

        // ====================== 【修复：清理API Key非法字符，解决请求头错误】 ======================
        string cleanKey = apiKey.Trim().Replace(" ", "").Replace("\n", "").Replace("\r", "").Replace("\t", "");
        req.SetRequestHeader("Authorization", "Bearer " + cleanKey);
        req.SetRequestHeader("Content-Type", "application/json");

        var operation = req.SendWebRequest();
        float waitTimer = 0f;
        bool hasShownWaitMsg = false;

        // 循环检测请求是否完成
        while (!operation.isDone)
        {
            waitTimer += Time.deltaTime;
            // 等待时间超过2秒且尚未显示提示时，回复用户
            if (waitTimer >= 2f && !hasShownWaitMsg)
            {
                answerText.text += "莫急，我正在思量...\n";
                // 滚动到底部
                if (contentScrollView != null) contentScrollView.verticalNormalizedPosition = 0;
                hasShownWaitMsg = true;
            }
            yield return null;
        }

        if (req.result == UnityWebRequest.Result.Success)
        {
            string formattedAnswer = null;
            try
            {
                var res = JsonUtility.FromJson<AiResponse>(req.downloadHandler.text);
                string rawAnswer = res.choices[0].message.content;

                // Markdown转TMP富文本
                formattedAnswer = MarkdownToTMP(rawAnswer);

                // 添加AI回答到历史
                chatHistory.Add(new Message { role = "assistant", content = rawAnswer });
                LimitHistoryLength();
            }
            catch
            {
                answerText.text += "我有些话不知如何说...";
            }

            if (!string.IsNullOrEmpty(formattedAnswer))
            {
                // 打字效果显示回答
                yield return StartCoroutine(TypeEffect(formattedAnswer));
            }
        }
        else
        {
            answerText.text += "·.";
        }

        isSending = false;
    }

    // Markdown转TMP富文本
    string MarkdownToTMP(string markdownText)
    {
        // 标题转换
        markdownText = System.Text.RegularExpressions.Regex.Replace(markdownText, @"###\s\*\*(.*?)\*\*", "<size=22><color=#8B4513><b>$1</b></color></size>");
        // 加粗转换
        markdownText = markdownText.Replace("**", "<b>").Replace("**", "</b>");
        // 列表转换
        markdownText = markdownText.Replace("- ", "• ");
        // 换行优化
        markdownText = markdownText.Replace("\n", "\n\n");
        return markdownText;
    }

    // 打字效果 + 自动滚动
    IEnumerator TypeEffect(string text)
    {
        foreach (char c in text)
        {
            try
            {
                answerText.text += c;
                if (contentScrollView != null)
                {
                    contentScrollView.verticalNormalizedPosition = 0;
                }
            }
            catch
            {
                // 如果遇到 TMP 不支持的字符，忽略异常继续打印后续字符
                continue;
            }
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    // 限制对话历史长度
    void LimitHistoryLength()
    {
        while (chatHistory.Count > 1 + maxHistoryRound * 2)
            chatHistory.RemoveAt(1);
    }

    [Serializable] public class AiResponse { public Choice[] choices; }
    [Serializable] public class Choice { public Message message; }
    [Serializable] public class Message { public string role; public string content; }
}