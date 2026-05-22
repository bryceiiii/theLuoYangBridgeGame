using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // 原有参数
    public bool useClick = true;
    public bool useCollision = false;
    public bool goToNextScene = false;
    public string nextSceneName = "NextScene";
    public GameObject popup; // 弹窗UI物体（拖拽赋值）
    public LayerMask interactiveLayer;

    // 新增：Debug调试功能开关（Inspector面板可视化控制）
    [Header("调试设置")]
    public bool isDebugMode = false; // 勾选=输出日志，取消=关闭所有日志

    // 新增：高亮相关参数（可在Inspector配置）
    public bool useHoverHighlight = true; // 是否启用悬停高亮
    public Color highlightColor = new Color(1.2f, 1.2f, 1.2f, 1f); // 高亮颜色（稍亮）
    public Color normalColor = Color.white; // 正常颜色
    private SpriteRenderer spriteRenderer; // 2D精灵渲染器（非UI物体用）
    private Image uiImage; // UI图片组件（UI物体用）
    private bool isHovering = false; // 是否正悬停在物体上

    // 新增：缩放/颜色过渡（整合 InkSpriteButton 的效果）
    [Header("悬停/点击缩放与颜色过渡")]
    public float hoverScale = 1.05f;
    public float pressScale = 0.96f;
    public float scaleAnimSpeed = 8f;
    public Color pressColor = new Color(0.85f, 0.82f, 0.76f, 1f);
    public float colorAnimSpeed = 8f;

    private Transform _targetTransform;
    private Vector3 _originalScale;
    private float _targetScale = 1f;
    private Color _targetColor;

    private void Awake()
    {
        // 自动获取物体上的渲染组件（二选一，根据你的物体类型）
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();

        // 初始化颜色
        if (spriteRenderer != null) normalColor = spriteRenderer.color;
        if (uiImage != null) normalColor = uiImage.color;

        // 初始化缩放目标 Transform（若 SpriteRenderer 或 Image 在子物体上也能正确缩放）
        _targetTransform = (spriteRenderer != null) ? spriteRenderer.transform : (uiImage != null ? uiImage.transform : transform);
        _originalScale = _targetTransform != null ? _targetTransform.localScale : Vector3.one;
        _targetScale = 1f;
        _targetColor = normalColor;

        // 初始化弹窗为隐藏状态
        if (popup != null)
        {
            popup.SetActive(false);
        }
        else
        {
            // 调试日志受开关控制
            if (isDebugMode) Debug.LogWarning("弹窗UI未赋值！请将popup预制体拖拽到SceneLoader的popup字段");
        }
    }

    private void Update()
    {
        // 平滑缩放（若启用了悬停缩放功能）
        if (_targetTransform != null)
        {
            Vector3 desired = _originalScale * _targetScale;
            _targetTransform.localScale = Vector3.Lerp(_targetTransform.localScale, desired, Time.unscaledDeltaTime * scaleAnimSpeed);
        }

        // 平滑颜色过渡（SpriteRenderer 或 UI Image）
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, _targetColor, Time.unscaledDeltaTime * colorAnimSpeed);
        }
        else if (uiImage != null)
        {
            uiImage.color = Color.Lerp(uiImage.color, _targetColor, Time.unscaledDeltaTime * colorAnimSpeed);
        }

        // 鼠标悬停检测
        if (useHoverHighlight)
        {
            CheckMouseHover();
        }

        // 原有点击检测逻辑（同时触发点击效果：按下时缩放+变色）
        if (Input.GetMouseButtonDown(0)) // 移除了对 useClick 的前置判断
        {
            if (isDebugMode) Debug.Log("检测到鼠标左键点击");

            // 正确处理坐标（解决z轴问题）
            Vector3 mouseWorldPos3D = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos3D.z = 0;
            Vector2 mouseWorldPos = mouseWorldPos3D;

            // 发射2D射线
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, interactiveLayer);

            if (hit)
            {
                if (isDebugMode) Debug.Log($"击中物体：{hit.collider.gameObject.name}");
                if (hit.collider.gameObject == this.gameObject)
                {
                    if (useClick)
                    {
                        if (isDebugMode) Debug.Log("击中当前物体，执行交互逻辑");
                        // 点击效果（按下）
                        _targetScale = pressScale;
                        _targetColor = pressColor;
                        HandleInteraction();
                    }
                    else
                    {
                        // ----- 当不在激活的下标点击时调用 MapUICOntroller 的错误提示 -----
                        if (MapUICOntroller.Instance != null)
                        {
                            if (isDebugMode) Debug.Log("点击了未激活的目标，触发错误提示");
                            MapUICOntroller.Instance.ClickWrongIcon();
                        }
                    }
                }
                else
                {
                    if (isDebugMode) Debug.Log($"击中的是{hit.collider.gameObject.name}，不是当前物体");
                }
            }
            else
            {
                if (isDebugMode) Debug.Log("未击中任何2D物体");
            }
        }

        // 鼠标抬起：恢复为悬停或默认状态
        if (useClick && Input.GetMouseButtonUp(0))
        {
            if (isHovering)
            {
                _targetScale = hoverScale;
                _targetColor = highlightColor;
            }
            else
            {
                _targetScale = 1f;
                _targetColor = normalColor;
            }
        }
    }

    // 检测鼠标悬停并处理高亮+弹窗显示（并控制缩放/颜色）
    private void CheckMouseHover()
    {
        // 1. 转换鼠标坐标
        Vector3 mouseWorldPos3D = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos3D.z = 0;
        Vector2 mouseWorldPos = mouseWorldPos3D;

        // 2. 发射2D射线检测悬停
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, interactiveLayer);

        if (hit && hit.collider.gameObject == this.gameObject)
        {
            // 鼠标悬停
            if (!isHovering)
            {
                isHovering = true;
                SetHighlight(true);
                ShowPopup(true);
                // 增加缩放与颜色效果：目标缩放为 hoverScale，目标颜色为 highlightColor
                _targetScale = hoverScale;
                _targetColor = highlightColor;
                if (isDebugMode) Debug.Log("鼠标悬停在物体上，高亮+显示弹窗+放大精灵");
            }
        }
        else
        {
            // 鼠标离开
            if (isHovering)
            {
                isHovering = false;
                SetHighlight(false);
                ShowPopup(false);
                // 恢复缩放与颜色
                _targetScale = 1f;
                _targetColor = normalColor;
                if (isDebugMode) Debug.Log("鼠标离开物体，恢复原色+隐藏弹窗+恢复缩放");
            }
        }
    }

    // 设置高亮/恢复原色
    private void SetHighlight(bool isHighlight)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = isHighlight ? highlightColor : normalColor;
        }
        else if (uiImage != null)
        {
            uiImage.color = isHighlight ? highlightColor : normalColor;
        }
        else
        {
            if (isDebugMode) Debug.LogWarning("物体没有SpriteRenderer或Image组件，无法高亮");
        }
    }

    // 显示/隐藏弹窗UI
    private void ShowPopup(bool isShow)
    {
        if (popup != null)
        {
            popup.SetActive(isShow);
        }
    }

    // 碰撞检测
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (useCollision && collision.gameObject.CompareTag("Player"))
        {
            HandleInteraction();
        }
    }

    // 交互逻辑
    public void HandleInteraction()
    {
        if (isDebugMode) Debug.Log($"进入交互逻辑：goToNextScene={goToNextScene}，场景名={nextSceneName}");

        if (popup != null && !popup.activeSelf)
        {
            popup.SetActive(true);
        }

        if (goToNextScene)
        {
            if (isDebugMode) Debug.Log("尝试加载场景：" + nextSceneName);
            try
            {
                SceneManager.LoadScene(nextSceneName);
            }
            catch (System.Exception e)
            {
                if (isDebugMode) Debug.LogError("场景加载失败：" + e.Message);
            }
        }
        else
        {
            if (isDebugMode) Debug.Log("未勾选goToNextScene，不加载场景");
        }
    }
}