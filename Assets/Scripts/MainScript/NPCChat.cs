using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class NPCChat : MonoBehaviour
{
    [Header("智谱 API 配置")]
    public string apiKey = "71e2f359489c4ad89f2b674dd13537f1.BfsX0CWbYE2ojJUc";
    public string model = "glm-4-flash";
    public string apiUrl = "https://open.bigmodel.cn/api/paas/v4/chat/completions";

    [Header("NPC 人设设定")]
    [TextArea(2, 6)]
    public string npcPersonality = "你是北宋泉州洛阳桥的工匠，亲身参与造桥。说话朴实、沉稳，符合宋代百姓语气，回答围绕造桥、石料、施工、洛阳桥历史，不用现代词汇。";

    [Header("记忆设置")]
    [Tooltip("保留最近多少轮对话，防止请求过长报错")]
    public int maxHistoryRound = 10;

    [Header("UI 绑定")]
    public InputField inputField;
    public Button sendBtn;
    public Text npcAnswerText;

    [Header("打字效果")]
    public float typeSpeed = 0.05f;

    // ====================== 【新增：限流修复变量】 ======================
    private bool isSending = false; // 防重复点击
    private float lastRequestTime = 0; // 上次请求时间
    private float minRequestInterval = 2f; // 最小请求间隔2秒
    private int retryCount = 0; // 429重试计数
    private int maxRetries = 3; // 最大重试次数

    // 对话历史
    private List<Message> chatHistory = new List<Message>();

    void Start()
    {
        if (sendBtn != null)
        {
            sendBtn.onClick.RemoveAllListeners();
            sendBtn.onClick.AddListener(OnSendClick);
        }

        // 初始化人设
        chatHistory.Add(new Message { role = "system", content = npcPersonality });
    }

    void OnSendClick()
    {
        // 1. 基础校验
        if (inputField == null || npcAnswerText == null) return;
        // 2. 防重复发送
        if (isSending)
        {
            npcAnswerText.text = "莫急，我正在思量...";
            return;
        }
        // 3. 请求间隔限制（核心防429）
        if (Time.time - lastRequestTime < minRequestInterval)
        {
            npcAnswerText.text = "稍等片刻，容我缓一缓...";
            return;
        }

        string question = inputField.text.Trim();
        if (string.IsNullOrEmpty(question)) return;

        npcAnswerText.text = "我想想...";
        inputField.text = "";

        // 锁定发送
        isSending = true;
        lastRequestTime = Time.time;
        StartCoroutine(RequestAI(question));
    }

    IEnumerator RequestAI(string question)
    {
        // 1. 添加用户问题
        chatHistory.Add(new Message { role = "user", content = question });

        // 2. 拼接JSON（你原版逻辑，不动）
        string messagesJson = "";
        for (int i = 0; i < chatHistory.Count; i++)
        {
            var msg = chatHistory[i];
            string content = msg.content.Replace("\\", "\\\\").Replace("\"", "\\\"");
            messagesJson += $@"{{""role"": ""{msg.role}"", ""content"": ""{content}""}},";
        }
        if (messagesJson.EndsWith(",")) messagesJson = messagesJson.TrimEnd(',');

        // 3. 构建请求
        string json = $@"{{
            ""model"": ""{model}"",
            ""messages"": [{messagesJson}]
        }}";

        using var req = new UnityWebRequest(apiUrl, "POST");
        byte[] data = System.Text.Encoding.UTF8.GetBytes(json);
        req.uploadHandler = new UploadHandlerRaw(data);
        req.downloadHandler = new DownloadHandlerBuffer();

        req.SetRequestHeader("Authorization", "Bearer " + apiKey.Trim());
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            try
            {
                var res = JsonUtility.FromJson<AiResponse>(req.downloadHandler.text);
                string answer = res.choices[0].message.content;

                chatHistory.Add(new Message { role = "assistant", content = answer });
                LimitHistoryLength();
                StartCoroutine(TypeEffect(answer));

                // 重置重试计数
                retryCount = 0;
            }
            catch
            {
                npcAnswerText.text = "我有些话不知如何说...";
            }
        }
        else
        {
            // ====================== 【新增：429自动重试】 ======================
            if (req.responseCode == 429 && retryCount < maxRetries)
            {
                retryCount++;
                float waitTime = retryCount * 2f; // 等待2/4/6秒
                npcAnswerText.text = $"今日往来人多，{waitTime}秒后再与你说...";
                yield return new WaitForSeconds(waitTime);
                // 重试请求
                StartCoroutine(RequestAI(question));
            }
            else
            {
                Debug.LogError($"请求失败: {req.error}, Code: {req.responseCode}");
                npcAnswerText.text = "你问的这个问题，我暂时无法回答...";
                retryCount = 0;
            }
        }

        // 解锁发送
        isSending = false;
    }

    // 限制历史长度（你原版逻辑）
    void LimitHistoryLength()
    {
        while (chatHistory.Count > 1 + maxHistoryRound * 2)
        {
            chatHistory.RemoveAt(1);
        }
    }

    // 打字效果（你原版逻辑）
    IEnumerator TypeEffect(string text)
    {
        npcAnswerText.text = "";
        foreach (char c in text)
        {
            npcAnswerText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    [Serializable] public class AiResponse { public Choice[] choices; }
    [Serializable] public class Choice { public Message message; }
    [Serializable]
    public class Message
    {
        public string role;
        public string content;
    }
}