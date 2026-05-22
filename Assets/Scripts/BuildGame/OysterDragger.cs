using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class OysterDragger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("拖拽配置")]
    public float dragAlpha = 0.6f;
    public float normalAlpha = 1f;
    public LayerMask triggerLayer;
    public float detectRadius = 1f;

    [Header("放置音效（可选）")]
    public AudioClip placeClip;
    [Range(0f, 1f)] public float placeVolume = 1f;

    [Header("调试开关")] // 新增：调试开关，可快速关闭日志
    public bool isDebug = true;

    private RectTransform _uiRect;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    private Vector2 _originPos;

    private GameObject _currentHit;
    private PlaceableObject _hitPlaceable;

    // 本地音源
    private AudioSource _audioSource;

    void Awake()
    {
        _uiRect = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
        _originPos = _uiRect.anchoredPosition;

        // 初始化本地 AudioSource（若未手动添加则自动添加）
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        // 调试：初始化校验日志
        if (isDebug)
        {
            if (_canvas == null)
                Debug.LogError($"【牡蛎拖拽调试】{gameObject.name} 未找到父级Canvas！请将UI放在Canvas下");
            else
                Debug.Log($"【牡蛎拖拽调试】{gameObject.name} 初始化完成，Canvas模式：{_canvas.renderMode}");

            if (Camera.main == null)
                Debug.LogError($"【牡蛎拖拽调试】场景中无主相机！请给相机添加MainCamera标签");
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = dragAlpha;
        _canvasGroup.blocksRaycasts = false;

        // 调试：开始拖拽日志
        if (isDebug)
            Debug.Log($"【牡蛎拖拽调试】{gameObject.name} 开始拖拽，初始位置：{_originPos}");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvas.transform as RectTransform,
            eventData.position,
            null,
            out localPoint
        );
        _uiRect.anchoredPosition = localPoint;
        CheckHit(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 复位UI
        _uiRect.anchoredPosition = _originPos;
        _canvasGroup.alpha = normalAlpha;
        _canvasGroup.blocksRaycasts = true;

        // 最终检测
        CheckHit(eventData.position);

        // 调试：输出结束拖拽时的检测结果
        if (isDebug)
        {
            Debug.Log($"【牡蛎拖拽调试】{gameObject.name} 结束拖拽");
            Debug.Log($"  → 检测到物体：{(_currentHit != null ? _currentHit.name : "无")}");
            Debug.Log($"  → 物体挂载PlaceableObject：{(_hitPlaceable != null ? "是" : "否")}");
            Debug.Log($"  → GameStateManager存在：{GameStateManager.Instance != null}");
            Debug.Log($"  → 物体子物体已激活：{(_currentHit != null ? IsChildActive(_currentHit) : "无物体")}");
        }

        // 核心规则：只有满足所有条件才标记牡蛎
        bool canMark = _currentHit != null
                      && _hitPlaceable != null
                      && GameStateManager.Instance != null
                      && IsChildActive(_currentHit);

        if (canMark)
        {
            GameStateManager.Instance.MarkOyster(_hitPlaceable, _currentHit);
            if (isDebug)
                Debug.Log($"【牡蛎拖拽调试】✅ 成功给 {_currentHit.name} 标记牡蛎");

            // 放置成功播放音效（若配置）
            if (placeClip != null)
            {
                if (_audioSource != null)
                {
                    _audioSource.PlayOneShot(placeClip, placeVolume);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(placeClip, Camera.main != null ? Camera.main.transform.position : Vector3.zero, placeVolume);
                }
            }
        }
        else
        {
            // 调试：输出标记失败的原因
            if (isDebug)
            {
                string failReason = "";
                if (_currentHit == null) failReason = "未检测到触发器物体";
                else if (_hitPlaceable == null) failReason = $"物体{_currentHit.name}未挂载PlaceableObject";
                else if (GameStateManager.Instance == null) failReason = "GameStateManager不存在";
                else if (!IsChildActive(_currentHit)) failReason = $"物体{_currentHit.name}子物体未激活（未放置）";

                Debug.LogWarning($"【牡蛎拖拽调试】❌ 标记牡蛎失败：{failReason}");
            }
        }

        // 重置状态
        _currentHit = null;
        _hitPlaceable = null;
    }

    void CheckHit(Vector2 screenPos)
    {
        if (Camera.main == null)
        {
            _currentHit = null;
            _hitPlaceable = null;
            return;
        }

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane + 1));
        worldPos.z = 0;

        Collider2D[] cols = Physics2D.OverlapCircleAll(worldPos, detectRadius, triggerLayer);

        if (isDebug)
        {
            Debug.Log($"【牡蛎拖拽调试】检测坐标（屏幕）：{screenPos} → （世界）：{worldPos}");
            Debug.Log($"【牡蛎拖拽调试】检测到触发器数量：{cols.Length}，检测半径：{detectRadius}，检测层级：{triggerLayer}");
        }

        // 重置状态
        _currentHit = null;
        _hitPlaceable = null;

        // 遍历所有碰撞到的物体，优先找【子物体已激活】的（已放置的物体）
        foreach (var col in cols)
        {
            GameObject obj = col.gameObject;
            PlaceableObject po = obj.GetComponent<PlaceableObject>();
            if (po != null && IsChildActive(obj))
            {
                _currentHit = obj;
                _hitPlaceable = po;
                if (isDebug)
                {
                    Debug.Log($"【牡蛎拖拽调试】✅ 找到已放置物体：{obj.name}（类型：{po.objectType}，位置ID：{po.positionID}）");
                }
                break; // 找到第一个符合条件的就停止
            }
        }

        // 如果没找到已激活的，再取第一个（仅用于调试提示）
        if (_currentHit == null && cols.Length > 0)
        {
            _currentHit = cols[0].gameObject;
            _hitPlaceable = _currentHit.GetComponent<PlaceableObject>();
            if (isDebug)
            {
                Debug.LogWarning($"【牡蛎拖拽调试】⚠️ 未找到已放置物体，取第一个检测到的：{_currentHit.name}（子物体未激活）");
            }
        }
        else if (cols.Length == 0 && isDebug)
        {
            Debug.Log($"【牡蛎拖拽调试】未检测到任何触发器（层级：{triggerLayer}）");
        }
    }

    // 判断：子物体是否已激活（是否已经放置）
    bool IsChildActive(GameObject parent)
    {
        bool hasActiveChild = false;
        foreach (Transform child in parent.transform)
        {
            if (child.gameObject.activeSelf)
            {
                hasActiveChild = true;
                break;
            }
        }

        // 调试：输出子物体激活状态
        if (isDebug)
        {
            int activeCount = 0;
            int totalCount = parent.transform.childCount;
            foreach (Transform child in parent.transform)
            {
                if (child.gameObject.activeSelf) activeCount++;
            }
            Debug.Log($"【牡蛎拖拽调试】{parent.name} 子物体状态：激活{activeCount}/{totalCount}");
        }

        return hasActiveChild;
    }

    // 可视化检测范围（Scene视图调试用）
    private void OnDrawGizmos()
    {
        if (Input.GetMouseButton(0) && Camera.main != null && isDebug)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            Gizmos.color = _currentHit != null ? Color.green : Color.red;
            Gizmos.DrawWireSphere(mouseWorldPos, detectRadius);

            // 调试：绘制检测半径（Scene视图更直观）
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(mouseWorldPos, 0.1f);
        }
    }
}