using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 游戏胜利文字淡入淡出脚本（沿用倒计时FadeText逻辑）
/// </summary>
public class VictoryTextFade : MonoBehaviour
{
    [Header("UI配置")]
    [Tooltip("拖拽赋值：游戏胜利的Text组件（挂在Canvas下）")]
    public Text victoryText;          // 胜利文字组件（对应倒计时的countdownTextPrefab）
    public Canvas canvas;             // 绑定场景中的Canvas（确保Text在Canvas下）
    [Tooltip("淡入/淡出的时长（秒）")]
    public float fadeDuration = 1f;   // 对应倒计时的fadeDuration
    [Tooltip("文字显示总时长（包含淡入+停留+淡出）")]
    public float totalDisplayTime = 4f; // 对应倒计时的displayTime

    // 单例实例（全局调用）
    public static VictoryTextFade instance;

    private void Awake()
    {
        // 1. 单例初始化（全局唯一）
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景不销毁
            // 同时保护Text物体不被销毁
            if (victoryText != null)
                DontDestroyOnLoad(victoryText.gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 2. 初始化校验（和倒计时脚本一致）
        if (canvas == null)
        {
            Debug.LogError("请将场景中的Canvas拖拽到VictoryTextFade的canvas字段！");
            return;
        }
        if (victoryText == null)
        {
            Debug.LogError("请给VictoryTextFade脚本赋值victoryText组件！");
            return;
        }

        // 3. 初始状态：文字透明隐藏（和倒计时脚本初始逻辑一致）
        Color initColor = victoryText.color;
        initColor.a = 0;
        victoryText.color = initColor;

        // 确保Text在Canvas下（防止UI不显示）
        if (victoryText.transform.parent != canvas.transform)
        {
            victoryText.transform.SetParent(canvas.transform);
            // 重置Text的RectTransform（居中显示，和倒计时逻辑一致）
            RectTransform rectTrans = victoryText.GetComponent<RectTransform>();
            rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
            rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
            rectTrans.pivot = new Vector2(0.5f, 0.5f);
            rectTrans.anchoredPosition = Vector2.zero; // 居中
        }
    }

    /// <summary>
    /// 公开触发方法（其他脚本调用这个方法即可）
    /// </summary>
    public void TriggerVictoryFade()
    {
        // 空值检查（和倒计时脚本的校验逻辑一致）
        if (victoryText == null || canvas == null)
        {
            Debug.LogWarning("胜利文字/Canvas组件丢失，无法触发淡入淡出！");
            return;
        }

        // 停止已有协程（防止重复触发）
        StopAllCoroutines();
        // 启动胜利文字渐变流程
        StartCoroutine(ShowVictoryTextWithFade());
    }

    /// <summary>
    /// 胜利文字核心流程：淡入 → 停留 → 淡出（复刻倒计时的循环逻辑）
    /// </summary>
    private IEnumerator ShowVictoryTextWithFade()
    {
        // 安全检查：Text被销毁则终止
        if (victoryText == null) yield break;

        // 步骤1：淡入（复用倒计时的FadeText协程）
        yield return StartCoroutine(FadeText(victoryText, 0f, 1f, fadeDuration));

        // 步骤2：计算停留时长（总时长 - 淡入时长 - 淡出时长）
        float stayTime = totalDisplayTime - 2 * fadeDuration;
        if (stayTime > 0)
            yield return new WaitForSeconds(stayTime);

        // 步骤3：淡出（复用倒计时的FadeText协程）
        yield return StartCoroutine(FadeText(victoryText, 1f, 0f, fadeDuration));

        Debug.Log("胜利文字显示结束！");
    }

    /// <summary>
    /// 完全复用倒计时脚本的FadeText逻辑（一字未改，仅参数适配）
    /// </summary>
    private IEnumerator FadeText(Text text, float startAlpha, float endAlpha, float duration)
    {
        // 逐帧检查：Text被销毁则立刻终止（核心防报错逻辑）
        if (text == null) yield break;

        float elapsedTime = 0f;
        Color originalColor = text.color;

        while (elapsedTime < duration)
        {
            // 每帧都检查Text是否存在，防止销毁后访问
            if (text == null) yield break;

            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            originalColor.a = currentAlpha;
            text.color = originalColor;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 最终赋值（再次检查Text是否存在）
        if (text != null)
        {
            originalColor.a = endAlpha;
            text.color = originalColor;
        }
    }

    /// <summary>
    /// 对象销毁时终止所有协程（防报错）
    /// </summary>
    private void OnDestroy()
    {
        StopAllCoroutines();
        if (instance == this)
            instance = null;
    }
}