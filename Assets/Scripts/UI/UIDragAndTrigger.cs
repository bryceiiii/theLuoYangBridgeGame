using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 拖拽UI脚本（新增【防重复放置】逻辑）
/// 1. 拖拽时UI透明度降低
/// 2. 🔥 禁止重复激活同一个触发器的子物体
/// 3. 拖拽结束后UI返回初始位置
/// 挂载在需要拖拽的UI物体上
/// </summary>
[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class UIDragAndTrigger : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("拖拽配置")]
    [Range(0f, 1f)] public float dragAlpha = 0.6f;
    [Range(0f, 1f)] public float normalAlpha = 1f;
    public LayerMask triggerLayer;
    public float detectRadius = 1f;

    [Header("物体关联配置")]
    public PlaceableType targetObjectType;

    [Header("放置音效（可选）")]
    public AudioClip placeClip;
    [Range(0f, 1f)] public float placeVolume = 1f;

    [Header("调试开关")]
    public bool isDebug = true;

    // 核心组件引用
    private RectTransform _uiRect;
    private CanvasGroup _canvasGroup;
    private Canvas _parentCanvas;
    private Vector2 _originalPos;
    private bool _isTriggerEntered = false;
    private GameObject _currentTriggerObj;
    private PlaceableObject _currentPlaceableObj;

    // 音频播放
    private AudioSource _audioSource;

    private void Awake()
    {
        _uiRect = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _parentCanvas = GetComponentInParent<Canvas>();

        _canvasGroup.alpha = normalAlpha;
        _originalPos = _uiRect.anchoredPosition;

        // 初始化本地 AudioSource（若未手动指定则自动添加）
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        if (GameStateManager.Instance == null)
        {
            Debug.LogError("场景中缺少GameStateManager！");
        }
    }

    #region 拖拽接口实现
    public void OnBeginDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = dragAlpha;
        _canvasGroup.blocksRaycasts = false;
        _originalPos = _uiRect.anchoredPosition;

        if (isDebug) Debug.Log("开始拖拽UI");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 newPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parentCanvas.transform as RectTransform,
            eventData.position,
            _parentCanvas.worldCamera,
            out newPos
        );
        _uiRect.anchoredPosition = newPos;

        CheckTriggerCollision(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = normalAlpha;
        _canvasGroup.blocksRaycasts = true;
        _uiRect.anchoredPosition = _originalPos;

        CheckTriggerCollision(eventData.position);

        // 🔥 核心修改：增加【未放置】判断，已放置的直接跳过
        if (GameStateManager.Instance != null
         && _isTriggerEntered
         && _currentTriggerObj != null
         && _currentPlaceableObj != null
         && !_currentPlaceableObj.isPlaced) // 👈 防重复关键
        {
            if (GameStateManager.Instance.CanPlaceObject(targetObjectType, _currentPlaceableObj.positionID))
            {
                ActivateTriggerChild(_currentTriggerObj);
                GameStateManager.Instance.RegisterPlaced(targetObjectType, _currentPlaceableObj.positionID);

                // 🔥 标记为已放置，永久禁止再次触发
                _currentPlaceableObj.isPlaced = true;
                if (isDebug) Debug.Log($"✅ 已放置成功：{_currentPlaceableObj.name}，禁止重复触发");

                // 播放放置音效（若已配置）
                if (placeClip != null)
                {
                    if (_audioSource != null)
                        _audioSource.PlayOneShot(placeClip, placeVolume);
                    else
                        AudioSource.PlayClipAtPoint(placeClip, Camera.main != null ? Camera.main.transform.position : Vector3.zero, placeVolume);
                }
            }
        }
        // 已放置的情况，打印日志提示
        else if (_currentPlaceableObj != null && _currentPlaceableObj.isPlaced)
        {
            
            if (isDebug) Debug.Log($"❌ 该位置已放置过，跳过激活：{_currentPlaceableObj.name}");
        }

        _isTriggerEntered = false;
        _currentTriggerObj = null;
        _currentPlaceableObj = null;
    }
    #endregion

    #region 核心逻辑
    private void CheckTriggerCollision(Vector2 screenPos)
    {
        Vector3 worldPos;

        if (_parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            if (Camera.main == null) { Debug.LogError("场景中没有主相机！"); return; }
            worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane + 1));
        }
        else
        {
            if (_parentCanvas.worldCamera == null) { Debug.LogError("Canvas的Render Camera未赋值！"); return; }
            worldPos = _parentCanvas.worldCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, _parentCanvas.worldCamera.nearClipPlane + 1));
        }
        worldPos.z = 0;

        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(worldPos, detectRadius, triggerLayer);
        if (hitColliders.Length > 0)
        {
            _isTriggerEntered = true;
            _currentTriggerObj = hitColliders[0].gameObject;
            _currentPlaceableObj = _currentTriggerObj.GetComponent<PlaceableObject>();

            if (_currentPlaceableObj == null)
            {
                Debug.LogError($"触发器物体{_currentTriggerObj.name}未挂载PlaceableObject组件！");
                _isTriggerEntered = false;
                _currentTriggerObj = null;
            }
        }
        else
        {
            _isTriggerEntered = false;
            _currentTriggerObj = null;
            _currentPlaceableObj = null;
        }
    }

    private void ActivateTriggerChild(GameObject triggerObj)
    {
        if (triggerObj == null) return;

        foreach (Transform child in triggerObj.transform)
        {
            child.gameObject.SetActive(true);
            if (isDebug) Debug.Log($"激活子物体：{child.name}");
        }
        TimelineTrigger.instance.dragNum++;
        Debug.Log("dragNum增加了！");
    }
    #endregion

    private void OnDrawGizmos()
    {
        if (Input.GetMouseButton(0) && _parentCanvas != null)
        {
            Vector3 mouseWorldPos = Camera.main != null ? Camera.main.ScreenToWorldPoint(Input.mousePosition) : Vector3.zero;
            mouseWorldPos.z = 0;
            Gizmos.color = _isTriggerEntered ? Color.green : Color.red;
            Gizmos.DrawWireSphere(mouseWorldPos, detectRadius);
        }
    }

    public void ResetUIPosition()
    {
        _uiRect.anchoredPosition = _originalPos;
        _canvasGroup.alpha = normalAlpha;
    }
}