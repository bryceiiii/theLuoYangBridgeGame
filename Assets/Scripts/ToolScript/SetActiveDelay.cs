using UnityEngine;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// 协程控制物体SetActive()的控制器
/// 挂载到任意GameObject（建议空物体），或直接作为静态工具调用
/// </summary>
[DisallowMultipleComponent]
public class ActiveController : MonoBehaviour
{
    [Header("调试模式（开启后打印日志）")]
    public bool debugMode = true;

    // 静态实例（无需挂载脚本，直接调用）
    private static ActiveController _instance;
    public static ActiveController Instance
    {
        get
        {
            if (_instance == null)
            {
                // 自动创建空物体挂载脚本
                GameObject obj = new GameObject("ActiveController");
                _instance = obj.AddComponent<ActiveController>();
                DontDestroyOnLoad(obj); // 跨场景保留
            }
            return _instance;
        }
    }

    private void Awake()
    {
        // 单例模式：避免重复创建
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    #region 核心功能：协程控制SetActive
    /// <summary>
    /// 延迟激活物体（协程）
    /// </summary>
    /// <param name="targetObj">目标物体</param>
    /// <param name="delayTime">延迟时间（秒）</param>
    public void ActivateWithDelay(GameObject targetObj, float delayTime = 0f)
    {
        if (CheckTargetValid(targetObj))
        {
            StartCoroutine(ActivateCoroutine(targetObj, delayTime));
        }
    }

    /// <summary>
    /// 延迟禁用物体（协程）
    /// </summary>
    /// <param name="targetObj">目标物体</param>
    /// <param name="delayTime">延迟时间（秒）</param>
    public void DeactivateWithDelay(GameObject targetObj, float delayTime = 0f)
    {
        if (CheckTargetValid(targetObj))
        {
            StartCoroutine(DeactivateCoroutine(targetObj, delayTime));
        }
    }

    /// <summary>
    /// 循环激活/禁用物体（协程）
    /// </summary>
    /// <param name="targetObj">目标物体</param>
    /// <param name="activeTime">激活时长（秒）</param>
    /// <param name="inactiveTime">禁用时长（秒）</param>
    /// <param name="loopCount">循环次数（-1=无限循环）</param>
    public void LoopActive(GameObject targetObj, float activeTime, float inactiveTime, int loopCount = -1)
    {
        if (CheckTargetValid(targetObj))
        {
            StartCoroutine(LoopActiveCoroutine(targetObj, activeTime, inactiveTime, loopCount));
        }
    }

    /// <summary>
    /// 停止所有协程（紧急停止）
    /// </summary>
    public void StopAllActiveCoroutines()
    {
        StopAllCoroutines();
        if (debugMode) Debug.Log("[ActiveController] 已停止所有协程");
    }
    #endregion

    #region 新增功能：渐变延时消失 / 出现
    /// <summary>
    /// 对目标物体进行延迟渐变淡出（支持 UI Graphic、CanvasGroup、SpriteRenderer、通用 Renderer 的 _Color），淡出结束后将物体 SetActive(false)。
    /// </summary>
    /// <param name="targetObj">目标物体</param>
    /// <param name="delayTime">开始淡出前的延迟（秒）</param>
    /// <param name="fadeDuration">淡出持续时间（秒）</param>
    public void FadeOutAndDeactivate(GameObject targetObj, float delayTime = 0f, float fadeDuration = 1f)
    {
        if (CheckTargetValid(targetObj))
        {
            StartCoroutine(FadeOutCoroutine(targetObj, delayTime, fadeDuration));
        }
    }

    /// <summary>
    /// 对目标物体进行延迟渐变出现（支持 UI Graphic、CanvasGroup、SpriteRenderer、通用 Renderer 的 _Color），出现前会先 SetActive(true) 并恢复原始 alpha。
    /// </summary>
    /// <param name="targetObj">目标物体</param>
    /// <param name="delayTime">开始出现前的延迟（秒）</param>
    /// <param name="fadeDuration">出现持续时间（秒）</param>
    public void FadeInAndActivate(GameObject targetObj, float delayTime = 0f, float fadeDuration = 1f)
    {
        if (CheckTargetValid(targetObj))
        {
            StartCoroutine(FadeInCoroutine(targetObj, delayTime, fadeDuration));
        }
    }

    private IEnumerator FadeOutCoroutine(GameObject targetObj, float delayTime, float fadeDuration)
    {
        // 等待初始延迟
        yield return new WaitForSeconds(delayTime);

        if (targetObj == null) yield break;

        // 1) 优先使用 CanvasGroup（如果目标或其子节点含有UI）
        CanvasGroup cg = targetObj.GetComponent<CanvasGroup>();
            if (cg == null)
        {
            // 如果对象或子物体包含 UI Graphic，则临时添加 CanvasGroup 到目标物体以便整体控制透明度
            if (targetObj.GetComponentInChildren<Graphic>(true) != null)
            {
                cg = targetObj.AddComponent<CanvasGroup>();
            }
        }

        if (fadeDuration <= 0f)
        {
            // 立即处理：直接将 alpha 设为 0 并禁用
            if (cg != null)
            {
                cg.alpha = 0f;
            }
            else
            {
                // 处理 Graphic
                var graphicsImmediate = targetObj.GetComponentsInChildren<Graphic>(true);
                foreach (var g in graphicsImmediate)
                {
                    if (g != null)
                    {
                        Color c = g.color;
                        c.a = 0f;
                        g.color = c;
                    }
                }
                // 处理 SpriteRenderer
                var srsImmediate = targetObj.GetComponentsInChildren<SpriteRenderer>(true);
                foreach (var sr in srsImmediate)
                {
                    if (sr != null)
                    {
                        Color c = sr.color;
                        c.a = 0f;
                        sr.color = c;
                    }
                }
                // 处理 Renderer (尝试修改 material 的 _Color)
                var rendsImmediate = targetObj.GetComponentsInChildren<Renderer>(true);
                foreach (var r in rendsImmediate)
                {
                    if (r != null && r.material != null && r.material.HasProperty("_Color"))
                    {
                        Color c = r.material.color;
                        c.a = 0f;
                        r.material.color = c;
                    }
                }
            }

            if (debugMode) Debug.Log($"[ActiveController] 立即淡出并禁用物体：{targetObj.name}");
            if (targetObj != null) targetObj.SetActive(false);
            yield break;
        }

        // 2) 如果有 CanvasGroup，逐帧修改 alpha
        if (cg != null)
        {
            float startAlpha = cg.alpha;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                if (targetObj == null) yield break;
                cg.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (targetObj != null) cg.alpha = 0f;
        }
        else
        {
            // 3) 没有 CanvasGroup，尝试分别处理 Graphic、SpriteRenderer、Renderer
            var graphics = targetObj.GetComponentsInChildren<Graphic>(true);
            var spriteRenderers = targetObj.GetComponentsInChildren<SpriteRenderer>(true);
            var renderers = targetObj.GetComponentsInChildren<Renderer>(true);

            // 缓存初始颜色
            Color[] gStart = null;
            if (graphics != null && graphics.Length > 0)
            {
                gStart = new Color[graphics.Length];
                for (int i = 0; i < graphics.Length; i++) gStart[i] = graphics[i]?.color ?? Color.clear;
            }

            Color[] srStart = null;
            if (spriteRenderers != null && spriteRenderers.Length > 0)
            {
                srStart = new Color[spriteRenderers.Length];
                for (int i = 0; i < spriteRenderers.Length; i++) srStart[i] = spriteRenderers[i]?.color ?? Color.clear;
            }

            Color[] rStart = null;
            if (renderers != null && renderers.Length > 0)
            {
                rStart = new Color[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    var mat = renderers[i]?.material;
                    rStart[i] = (mat != null && mat.HasProperty("_Color")) ? mat.color : Color.clear;
                }
            }

            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                if (targetObj == null) yield break;
                float t = elapsed / fadeDuration;

                if (graphics != null)
                {
                    for (int i = 0; i < graphics.Length; i++)
                    {
                        if (graphics[i] == null) continue;
                        Color c = gStart[i];
                        c.a = Mathf.Lerp(c.a, 0f, t);
                        graphics[i].color = c;
                    }
                }

                if (spriteRenderers != null)
                {
                    for (int i = 0; i < spriteRenderers.Length; i++)
                    {
                        if (spriteRenderers[i] == null) continue;
                        Color c = srStart[i];
                        c.a = Mathf.Lerp(c.a, 0f, t);
                        spriteRenderers[i].color = c;
                    }
                }

                if (renderers != null)
                {
                    for (int i = 0; i < renderers.Length; i++)
                    {
                        if (renderers[i] == null) continue;
                        var mat = renderers[i].material;
                        if (mat != null && mat.HasProperty("_Color"))
                        {
                            Color c = rStart[i];
                            c.a = Mathf.Lerp(c.a, 0f, t);
                            mat.color = c;
                        }
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            // 确保 alpha 为 0
            if (graphics != null)
            {
                for (int i = 0; i < graphics.Length; i++)
                {
                    if (graphics[i] == null) continue;
                    Color c = graphics[i].color;
                    c.a = 0f;
                    graphics[i].color = c;
                }
            }

            if (spriteRenderers != null)
            {
                for (int i = 0; i < spriteRenderers.Length; i++)
                {
                    if (spriteRenderers[i] == null) continue;
                    Color c = spriteRenderers[i].color;
                    c.a = 0f;
                    spriteRenderers[i].color = c;
                }
            }

            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null) continue;
                    var mat = renderers[i].material;
                    if (mat != null && mat.HasProperty("_Color"))
                    {
                        Color c = mat.color;
                        c.a = 0f;
                        mat.color = c;
                    }
                }
            }
        }

        if (debugMode) Debug.Log($"[ActiveController] 淡出完成并禁用物体：{targetObj.name}");
        if (targetObj != null) targetObj.SetActive(false);

        // 若我们临时添加了 CanvasGroup，可以选择保留或销毁（此处不销毁以免影响后续动画，若需销毁可在此处调用 Destroy(cg)）
        yield break;
    }

    private IEnumerator FadeInCoroutine(GameObject targetObj, float delayTime, float fadeDuration)
    {
        // 等待初始延迟
        yield return new WaitForSeconds(delayTime);

        if (targetObj == null) yield break;

        // 确保对象处于激活状态以便获取子组件并显示
        if (!targetObj.activeSelf) targetObj.SetActive(true);

        // 1) 优先使用 CanvasGroup（如果目标或其子节点含有UI）
        CanvasGroup cg = targetObj.GetComponent<CanvasGroup>();
        bool addedCanvasGroup = false;
        if (cg == null)
        {
            if (targetObj.GetComponentInChildren<Graphic>(true) != null)
            {
                cg = targetObj.AddComponent<CanvasGroup>();
                addedCanvasGroup = true;
            }
        }

        if (fadeDuration <= 0f)
        {
            // 立即处理：直接将 alpha 设为 原始或 1 并激活
            if (cg != null)
            {
                cg.alpha = 1f;
            }
            else
            {
                var graphicsImmediate = targetObj.GetComponentsInChildren<Graphic>(true);
                foreach (var g in graphicsImmediate)
                {
                    if (g != null)
                    {
                        Color c = g.color;
                        c.a = 1f;
                        g.color = c;
                    }
                }
                var srsImmediate = targetObj.GetComponentsInChildren<SpriteRenderer>(true);
                foreach (var sr in srsImmediate)
                {
                    if (sr != null)
                    {
                        Color c = sr.color;
                        c.a = 1f;
                        sr.color = c;
                    }
                }
                var rendsImmediate = targetObj.GetComponentsInChildren<Renderer>(true);
                foreach (var r in rendsImmediate)
                {
                    if (r != null && r.material != null && r.material.HasProperty("_Color"))
                    {
                        Color c = r.material.color;
                        c.a = 1f;
                        r.material.color = c;
                    }
                }
            }

            if (debugMode) Debug.Log($"[ActiveController] 立即淡入并激活物体：{targetObj.name}");
            yield break;
        }

        // 2) 如果有 CanvasGroup，逐帧修改 alpha（从 0 到 原始）
        if (cg != null)
        {
            float targetAlpha = cg.alpha;
            // 如果我们刚添加的 CanvasGroup，默认 alpha 为 1；若已有则以当前值为目标
            if (addedCanvasGroup) targetAlpha = 1f;
            cg.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                if (targetObj == null) yield break;
                cg.alpha = Mathf.Lerp(0f, targetAlpha, elapsed / fadeDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (targetObj != null) cg.alpha = targetAlpha;
        }
        else
        {
            // 3) 没有 CanvasGroup，分别处理 Graphic、SpriteRenderer、Renderer（缓存目标 alpha 并从 0 插值到目标值）
            var graphics = targetObj.GetComponentsInChildren<Graphic>(true);
            var spriteRenderers = targetObj.GetComponentsInChildren<SpriteRenderer>(true);
            var renderers = targetObj.GetComponentsInChildren<Renderer>(true);

            Color[] gTarget = null;
            if (graphics != null && graphics.Length > 0)
            {
                gTarget = new Color[graphics.Length];
                for (int i = 0; i < graphics.Length; i++)
                {
                    gTarget[i] = graphics[i]?.color ?? Color.clear;
                    if (graphics[i] != null)
                    {
                        Color c0 = gTarget[i];
                        c0.a = 0f;
                        graphics[i].color = c0; // 先置为 0
                    }
                }
            }

            Color[] srTarget = null;
            if (spriteRenderers != null && spriteRenderers.Length > 0)
            {
                srTarget = new Color[spriteRenderers.Length];
                for (int i = 0; i < spriteRenderers.Length; i++)
                {
                    srTarget[i] = spriteRenderers[i]?.color ?? Color.clear;
                    if (spriteRenderers[i] != null)
                    {
                        Color c0 = srTarget[i];
                        c0.a = 0f;
                        spriteRenderers[i].color = c0;
                    }
                }
            }

            Color[] rTarget = null;
            if (renderers != null && renderers.Length > 0)
            {
                rTarget = new Color[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    var mat = renderers[i]?.material;
                    rTarget[i] = (mat != null && mat.HasProperty("_Color")) ? mat.color : Color.clear;
                    if (mat != null && mat.HasProperty("_Color"))
                    {
                        Color c0 = rTarget[i];
                        c0.a = 0f;
                        mat.color = c0;
                    }
                }
            }

            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                if (targetObj == null) yield break;
                float t = elapsed / fadeDuration;

                if (graphics != null)
                {
                    for (int i = 0; i < graphics.Length; i++)
                    {
                        if (graphics[i] == null) continue;
                        Color goal = gTarget[i];
                        Color cur = goal;
                        cur.a = Mathf.Lerp(0f, goal.a, t);
                        graphics[i].color = cur;
                    }
                }

                if (spriteRenderers != null)
                {
                    for (int i = 0; i < spriteRenderers.Length; i++)
                    {
                        if (spriteRenderers[i] == null) continue;
                        Color goal = srTarget[i];
                        Color cur = goal;
                        cur.a = Mathf.Lerp(0f, goal.a, t);
                        spriteRenderers[i].color = cur;
                    }
                }

                if (renderers != null)
                {
                    for (int i = 0; i < renderers.Length; i++)
                    {
                        if (renderers[i] == null) continue;
                        var mat = renderers[i].material;
                        if (mat != null && mat.HasProperty("_Color"))
                        {
                            Color goal = rTarget[i];
                            Color cur = goal;
                            cur.a = Mathf.Lerp(0f, goal.a, t);
                            mat.color = cur;
                        }
                    }
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            // 确保恢复目标 alpha
            if (graphics != null)
            {
                for (int i = 0; i < graphics.Length; i++)
                {
                    if (graphics[i] == null) continue;
                    Color c = graphics[i].color;
                    c.a = gTarget[i].a;
                    graphics[i].color = c;
                }
            }

            if (spriteRenderers != null)
            {
                for (int i = 0; i < spriteRenderers.Length; i++)
                {
                    if (spriteRenderers[i] == null) continue;
                    Color c = spriteRenderers[i].color;
                    c.a = srTarget[i].a;
                    spriteRenderers[i].color = c;
                }
            }

            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null) continue;
                    var mat = renderers[i].material;
                    if (mat != null && mat.HasProperty("_Color"))
                    {
                        Color c = mat.color;
                        c.a = rTarget[i].a;
                        mat.color = c;
                    }
                }
            }
        }

        if (debugMode) Debug.Log($"[ActiveController] 淡入完成并激活物体：{targetObj.name}");
        yield break;
    }
    #endregion

    #region 协程实现（私有)
    /// <summary>
    /// 激活物体的协程
    /// </summary>
    private IEnumerator ActivateCoroutine(GameObject targetObj, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        if (targetObj != null) // 二次校验：防止协程执行中物体被销毁
        {
            targetObj.SetActive(true);
            if (debugMode) Debug.Log($"[ActiveController] 延迟{delayTime}秒激活物体：{targetObj.name}");
        }
    }

    /// <summary>
    /// 禁用物体的协程
    /// </summary>
    private IEnumerator DeactivateCoroutine(GameObject targetObj, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        if (targetObj != null)
        {
            targetObj.SetActive(false);
            if (debugMode) Debug.Log($"[ActiveController] 延迟{delayTime}秒禁用物体：{targetObj.name}");
        }
    }

    /// <summary>
    /// 循环激活/禁用的协程
    /// </summary>
    private IEnumerator LoopActiveCoroutine(GameObject targetObj, float activeTime, float inactiveTime, int loopCount)
    {
        int currentLoop = 0;
        while (loopCount == -1 || currentLoop < loopCount)
        {
            // 激活
            targetObj.SetActive(true);
            if (debugMode) Debug.Log($"[ActiveController] 循环{currentLoop + 1}：激活物体{targetObj.name}，持续{activeTime}秒");
            yield return new WaitForSeconds(activeTime);

            // 禁用
            targetObj.SetActive(false);
            if (debugMode) Debug.Log($"[ActiveController] 循环{currentLoop + 1}：禁用物体{targetObj.name}，持续{inactiveTime}秒");
            yield return new WaitForSeconds(inactiveTime);

            currentLoop++;
        }

        if (debugMode) Debug.Log($"[ActiveController] 物体{targetObj.name}循环激活禁用完成，共{currentLoop}次");
    }
    #endregion

    #region 辅助方法：空值校验
    /// <summary>
    /// 校验目标物体是否有效
    /// </summary>
    private bool CheckTargetValid(GameObject targetObj)
    {
        if (targetObj == null)
        {
            Debug.LogError("[ActiveController] 目标物体为空！");
            return false;
        }
        return true;
    }
    #endregion

    public void StartPulsing(Image Img)
    {
        StartPulse(Img);
    }
    // 用于跟踪正在脉动的协程与原始颜色，便于停止并还原
    private Coroutine _pulseCoroutine;
    private Image _pulsingImage;
    private Color _originalColor;
    /// <summary>
    /// 启动让指定 Image 循环由暗到亮再到暗的效果，持续 totalDuration 秒，结束后恢复原色
    /// 返回启动的 Coroutine（可用于 StopCoroutine）
    /// </summary>
    public Coroutine StartPulse(Image img, float pulsePeriod = 1f, float totalDuration = 6f, float darkMultiplier = 0.5f)
    {
        if (img == null) return null;

        //// 如果已有在运行的脉动，先停止并还原
        //if (_pulseCoroutine != null)
        //{
        //    StopPulse();
        //}

        _pulsingImage = img;
        _originalColor = img.color;
        _pulseCoroutine = StartCoroutine(PulseImageCoroutine(img, pulsePeriod, totalDuration, Mathf.Clamp01(darkMultiplier)));
        return _pulseCoroutine;
    }

    // 立即停止当前脉动并还原到原始颜色
    public void StopPulse()
    {
        if (_pulseCoroutine != null)
        {
            StopCoroutine(_pulseCoroutine);
            _pulseCoroutine = null;
        }

        if (_pulsingImage != null)
        {
            _pulsingImage.color = _originalColor;
            _pulsingImage = null;
        }
    }

    // 协程：在 totalDuration 时间内循环由暗->亮->暗（使用 PingPong），结束后还原
    private IEnumerator PulseImageCoroutine(Image img, float pulsePeriod, float totalDuration, float darkMultiplier)
    {
        // 保护性检查
        if (img == null)
        {
            _pulseCoroutine = null;
            yield break;
        }

        Color orig = img.color;
        Color dark = new Color(orig.r * darkMultiplier, orig.g * darkMultiplier, orig.b * darkMultiplier, orig.a);

        float elapsed = 0f;
        // 使用 PingPong 生成 0->1->0 的周期值
        while (elapsed < totalDuration)
        {
            float ping = Mathf.PingPong(elapsed, pulsePeriod) / pulsePeriod; // 0..1..0
            img.color = Color.Lerp(dark, orig, ping);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 结束时确保还原原色
        img.color = orig;

        // 清理状态
        _pulseCoroutine = null;
        _pulsingImage = null;
    }

}