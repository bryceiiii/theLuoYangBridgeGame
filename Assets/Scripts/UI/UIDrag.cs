using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;

/// <summary>
/// 拖拽UI到目标游戏物体（拖拽时UI渐变透明，释放触发Timeline并清除UI）
/// 适配《蔡襄造洛阳桥》2D游戏
/// </summary>
[RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
public class DragUIToObjectTrigger : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    // 新增：UI清除方式枚举（隐藏/销毁，按需选择）
    public enum UIClearMode
    {
        Hide, // 隐藏UI（可恢复，推荐）
        Destroy // 销毁UI（不可恢复）
    }

    [Header("=== 拖拽目标配置 ===")]
    [Tooltip("拖拽的目标游戏物体（如场景中的桥、角色）")]
    public GameObject targetObject;
    [Tooltip("拖拽生效的距离阈值（像素，越小越精准）")]
    public float triggerDistance = 100f;

    [Header("=== 透明度配置 ===")]
    [Tooltip("UI初始不透明度（1=完全不透明）")]
    public float initAlpha = 1f;
    [Tooltip("UI靠近目标时的最小透明度（0=完全透明）")]
    public float minAlpha = 0.2f;

    [Header("=== Timeline配置 ===")]
    [Tooltip("场景中的Playable Director组件")]
    public PlayableDirector playableDirector;
    [Tooltip("是否允许重复触发Timeline")]
    public bool allowRepeatTrigger = false;

    [Header("=== UI清除配置 ===")] // 新增UI清除配置
    [Tooltip("Timeline播放时的UI清除方式")]
    public UIClearMode uiClearMode = UIClearMode.Hide;
    [Tooltip("销毁UI的延迟时间（秒，避免帧内逻辑冲突）")]
    public float destroyDelay = 0.1f;

    // 组件引用
    private RectTransform uiRect;
    private CanvasGroup canvasGroup;
    private Camera mainCamera;
    private Vector2 initUIPos;
    private bool isTimelineTriggered = false;
    private bool isDragging = false;

    void Start()
    {
        // 获取组件
        uiRect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        mainCamera = Camera.main;

        // 初始化
        canvasGroup.alpha = initAlpha;
        canvasGroup.blocksRaycasts = true;
        initUIPos = uiRect.anchoredPosition;

        // 禁用Timeline自动播放
        if (playableDirector != null)
        {
            playableDirector.playOnAwake = false;
        }
    }

    #region 拖拽接口实现
    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        initUIPos = uiRect.anchoredPosition;
        canvasGroup.blocksRaycasts = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || targetObject == null) return;

        // 移动UI到鼠标位置
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            uiRect.parent as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPos
        );
        uiRect.anchoredPosition = localPos;

        // 渐变透明度
        UpdateUIAplhaByDistance();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        // 检测是否触发Timeline
        if (IsUIOverTargetObject() && (allowRepeatTrigger || !isTimelineTriggered))
        {
            TriggerTimeline();
            // 新增：触发Timeline后立即清除UI
            ClearUI();
            isTimelineTriggered = !allowRepeatTrigger;
            Debug.Log("UI拖拽到目标物体，触发Timeline并清除UI！");
        }
        else
        {
            // 未触发则还原UI
            ResetUI();
        }
    }
    #endregion

    #region 核心辅助方法
    private void UpdateUIAplhaByDistance()
    {
        Vector3 targetScreenPos = mainCamera.WorldToScreenPoint(targetObject.transform.position);
        Vector3 uiScreenPos = uiRect.position;

        float distance = Vector2.Distance(new Vector2(targetScreenPos.x, targetScreenPos.y),
                                          new Vector2(uiScreenPos.x, uiScreenPos.y));

        if (distance > triggerDistance)
        {
            canvasGroup.alpha = initAlpha;
        }
        else
        {
            canvasGroup.alpha = Mathf.Lerp(minAlpha, initAlpha, distance / triggerDistance);
        }
    }

    private bool IsUIOverTargetObject()
    {
        Vector3 targetScreenPos = mainCamera.WorldToScreenPoint(targetObject.transform.position);
        Vector3 uiScreenPos = uiRect.position;
        float distance = Vector2.Distance(new Vector2(targetScreenPos.x, targetScreenPos.y),
                                          new Vector2(uiScreenPos.x, uiScreenPos.y));
        return distance <= triggerDistance;
    }

    private void TriggerTimeline()
    {
        if (playableDirector != null)
        {
            playableDirector.Play();
        }
        else
        {
            Debug.LogWarning("Playable Director未配置！", this);
        }
    }

    private void ResetUI()
    {
        uiRect.anchoredPosition = initUIPos;
        canvasGroup.alpha = initAlpha;
    }

    // 新增：清除UI的核心方法
    private void ClearUI()
    {
        switch (uiClearMode)
        {
            case UIClearMode.Hide:
                // 隐藏UI（禁用交互+设为不可见，可恢复）
                canvasGroup.blocksRaycasts = false; // 禁止后续交互
                gameObject.SetActive(false); // 隐藏整个UI物体
                break;
            case UIClearMode.Destroy:
                // 销毁UI（不可恢复，延迟销毁避免帧内逻辑冲突）
                Destroy(gameObject, destroyDelay);
                break;
        }
    }
    #endregion

    private void OnValidate()
    {
        if (targetObject == null)
        {
            Debug.LogWarning("请配置拖拽的目标游戏物体！", this);
        }
        if (playableDirector == null)
        {
            Debug.LogWarning("请配置Playable Director组件！", this);
        }
        // 新增校验：销毁延迟不能为负
        if (destroyDelay < 0)
        {
            destroyDelay = 0.1f;
            Debug.LogWarning("销毁延迟不能为负数，已自动设为0.1秒！", this);
        }
    }

    // 可选：如果允许重复触发，重新显示UI的方法（需手动调用）
    public void ShowUIAgain()
    {
        if (uiClearMode == UIClearMode.Hide && !gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = initAlpha;
            isTimelineTriggered = false; // 重置触发标记
        }
    }
}