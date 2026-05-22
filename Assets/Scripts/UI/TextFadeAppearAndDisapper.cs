using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class UIFadeAutoShow : MonoBehaviour
{
    [Header("【精准时间】淡入淡出总时长（秒）")]
    public float fadeDuration = 1f;

    [Header("【精准】淡入后停留时间（秒）")]
    public float showDuration = 3f;

    [Header("🔥 启动时自动播放淡入淡出")]
    [Tooltip("开启后：游戏运行时自动显示并执行渐变动画")]
    public bool autoPlayOnStart = false; // 面板开关：开启/关闭启动自动展示

    private CanvasGroup _canvasGroup;
    private Coroutine _currentFade;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0;

    }

    private void Start()
    {
        // 启动时自动播放（面板开关控制）
        if (autoPlayOnStart)
        {
            ShowImage();
        }
    }

    /// <summary>
    /// 外部调用：显示图片并执行渐变
    /// </summary>
    public void ShowImage()
    {
        gameObject.SetActive(true);
    }

    // 激活自动执行：淡入 → 停留 → 淡出 → 隐藏
    void OnEnable()//不能自己激活自己
    {
        StopCurrentFade();
        _currentFade = StartCoroutine(AutoFadeSequence());
    }

    // 自动流程（时间100%精准）
    IEnumerator AutoFadeSequence()
    {
        // 1. 淡入
        yield return Fade(0f, 1f);

        // 2. 停留
        yield return new WaitForSeconds(showDuration);

        // 3. 淡出
        yield return Fade(1f, 0f);

        // 4. 隐藏物体
        gameObject.SetActive(false);
    }

    // 精准计时渐变
    IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsedTime = 0f;
        _canvasGroup.alpha = startAlpha;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;
    }

    // 停止协程防止冲突
    void StopCurrentFade()
    {
        if (_currentFade != null)
            StopCoroutine(_currentFade);
    }
}