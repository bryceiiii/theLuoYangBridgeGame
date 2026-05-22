using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountdownController : MonoBehaviour
{
    [Header("倒计时配置")]
    public Text countdownTextPrefab;
    public Canvas canvas;
    public float displayTime = 1.0f;
    public float fadeDuration = 0.2f;
    public Vector2 canvasPosition = new Vector2(0, 0);
    public float delayBeforeStart = 5f; // 倒计时开始前的延迟时间
    [Header("游戏胜利配置")]
    public string victoryText = "游戏胜利！";
    public Image victoryPanel; // 可选：如果你想在胜利时显示一个背景面板
    public float victoryDisplayTime = 2f;

    private string[] countdownNumbers = { "3", "2", "1", "游戏开始" };
    private Text currentText;

    // 单例，方便其他脚本调用
    public static CountdownController instance;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        if (victoryPanel != null)
        {
            // 初始化时隐藏背景面板，并将透明度设为 0
            Color panelColor = victoryPanel.color;
            panelColor.a = 0f;
            victoryPanel.color = panelColor;
            victoryPanel.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        if (canvas == null)
        {
            Debug.LogError("请先将场景中的Canvas拖拽到CountdownController的canvas字段！");
            return;
        }

        StartCoroutine(StartCountdownWithFade());
    }

    IEnumerator StartCountdownWithFade()
    {
        

        UIManager.Instance.gameCountdowning = true;
        GameManager.Instance.canControlCaiXiang = false;
        yield return new WaitForSeconds(delayBeforeStart);
        currentText = Instantiate(countdownTextPrefab, canvas.transform);
        RectTransform rectTrans = currentText.GetComponent<RectTransform>();
        rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
        rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        rectTrans.anchoredPosition = canvasPosition;

        Color textColor = currentText.color;
        textColor.a = 0;
        currentText.color = textColor;

        foreach (string content in countdownNumbers)
        {
            currentText.text = content;

            yield return StartCoroutine(FadeText(currentText, 0f, 1f, fadeDuration));

            float stayTime = displayTime - 2 * fadeDuration;
            if (stayTime > 0)
                yield return new WaitForSeconds(stayTime);

            yield return StartCoroutine(FadeText(currentText, 1f, 0f, fadeDuration));
        }

        Destroy(currentText.gameObject);
        Debug.Log("游戏正式开始！");
        GameManager.Instance.canControlCaiXiang = true;
        UIManager.Instance.gameCountdowning = false;
    }

    // ===================== 你要的：游戏胜利淡入淡出 =====================
    public void ShowGameVictory()
    {
        StartCoroutine(ShowVictory());
    }

    IEnumerator ShowVictory()
    {
        // 激活背景面板
        if (victoryPanel != null)
        {
            victoryPanel.gameObject.SetActive(true);
        }

        currentText = Instantiate(countdownTextPrefab, canvas.transform);
        RectTransform rectTrans = currentText.GetComponent<RectTransform>();
        rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
        rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
        rectTrans.pivot = new Vector2(0.5f, 0.5f);
        rectTrans.anchoredPosition = canvasPosition;

        currentText.text = victoryText;

        Color textColor = currentText.color;
        textColor.a = 0;
        currentText.color = textColor;

        // 淡入：同时处理文字和面板（如果有）
        float elapsedTime = 0f;
        Color startPanelColor = victoryPanel != null ? victoryPanel.color : Color.clear;
        float startPanelAlpha = startPanelColor.a;

        while (elapsedTime < fadeDuration)
        {
            float currentAlpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            
            textColor.a = currentAlpha;
            currentText.color = textColor;

            if (victoryPanel != null)
            {
                startPanelColor.a = Mathf.Lerp(startPanelAlpha, 1f, elapsedTime / fadeDuration);
                victoryPanel.color = startPanelColor;
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        textColor.a = 1f;
        currentText.color = textColor;
        if (victoryPanel != null)
        {
            startPanelColor.a = 1f;
            victoryPanel.color = startPanelColor;
        }

        // 停留
        float stayTime = victoryDisplayTime - 2 * fadeDuration;
        if (stayTime > 0)
            yield return new WaitForSeconds(stayTime);

        // 淡出：同时处理文字和面板
        elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            float currentAlpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            
            textColor.a = currentAlpha;
            currentText.color = textColor;

            if (victoryPanel != null)
            {
                startPanelColor.a = currentAlpha;
                victoryPanel.color = startPanelColor;
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        textColor.a = 0f;
        currentText.color = textColor;
        if (victoryPanel != null)
        {
            startPanelColor.a = 0f;
            victoryPanel.color = startPanelColor;
            victoryPanel.gameObject.SetActive(false); // 淡出后将其禁用
        }

        Destroy(currentText.gameObject);
    }

    // ===================== 你原来的淡入淡出，完全不动 =====================
    IEnumerator FadeText(Text text, float startAlpha, float endAlpha, float duration)
    {
        float elapsedTime = 0f;
        Color originalColor = text.color;

        while (elapsedTime < duration)
        {
            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            originalColor.a = currentAlpha;
            text.color = originalColor;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        originalColor.a = endAlpha;
        text.color = originalColor;
    }
}