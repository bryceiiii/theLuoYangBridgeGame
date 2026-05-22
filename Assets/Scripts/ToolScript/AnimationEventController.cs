using UnityEngine;
using UnityEngine.Events;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class AnimationEventController : MonoBehaviour
{
    [Header("调试设置")]
    [Tooltip("开启后将在 Console 打印监控进度及到达条件的信息")]
    public bool debugMode = false;

    [Header("动画设置")]
    [Tooltip("需要监控播放完成的动画状态名称")]
    public string targetAnimationName = "YourAnimationName";

    [Tooltip("在动画播放到哪一层（默认是0层，即Base Layer）")]
    public int animationLayer = 0;

    [Tooltip("是否允许在动画播完触发事件后，自动重置并再次监控下一次播放？")]
    public bool loopMonitoring = true;

    [Header("事件设置")]
    [Tooltip("动画播放完成后要触发的事件")]
    public UnityEvent onAnimationComplete;

    private Animator _animator;
    private bool _isMonitoring = false;
    private Coroutine _monitorCoroutine;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// 开始监控动画。你可以直接在Start中调用，或者通过其他脚本按需调用
    /// </summary>
    public void StartMonitoring()
    {
        if (_isMonitoring)
        {
            if (debugMode) Debug.Log("AnimationEventController: 已在监控中，忽略重复启动。");
            return;
        }

        if (string.IsNullOrEmpty(targetAnimationName))
        {
            Debug.LogWarning("AnimationEventController: 目标动画名称为空！");
            return;
        }

        if (debugMode) Debug.Log($"AnimationEventController: 开始监控动画 [{targetAnimationName}]");
        _monitorCoroutine = StartCoroutine(MonitorAnimation());
    }

    /// <summary>
    /// 当物体被启用时（例如单纯禁用了再重新启用），自动重新开始监控
    /// 这是解决单纯禁用/启用失效的关键
    /// </summary>
    private void OnEnable()
    {
        // 每次启用时强制重置监控状态，避免上一次的脏状态残留
        _isMonitoring = false; 
        if (_monitorCoroutine != null)
        {
            StopCoroutine(_monitorCoroutine);
            _monitorCoroutine = null;
        }
        StartMonitoring();
    }

    private void OnDisable()
    {
        // 禁用时清理协程和状态，确保下次启用是白纸状态
        StopMonitoring();
    }

    private IEnumerator MonitorAnimation()
    {
        _isMonitoring = true;

        while (true)
        {
            if (debugMode) Debug.Log($"AnimationEventController: 等待进入动画状态 [{targetAnimationName}]...");

            // 1. 等待Animator过渡到目标动画状态
            while (true)
            {
                AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(animationLayer);
                if (stateInfo.IsName(targetAnimationName))
                {
                    float frac = stateInfo.normalizedTime - Mathf.Floor(stateInfo.normalizedTime);
                    if (stateInfo.normalizedTime < 1.0f || frac < 0.95f) 
                    {
                        if (debugMode) Debug.Log($"AnimationEventController: 已进入目标动画状态 [{targetAnimationName}]，开始监控播放进度。当前 normalizedTime={stateInfo.normalizedTime}");
                        break;
                    }
                }
                yield return null; // 等待下一帧
            }

            // 2. 等待目标动画播放完成
            while (true)
            {
                AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(animationLayer);

                // 如果已经被意外切走到其他动画，跳出等待进度循环，回到外层继续等待进入
                if (!stateInfo.IsName(targetAnimationName))
                {
                    if (debugMode) Debug.LogWarning($"AnimationEventController: 动画被切走，离开目标动画 [{targetAnimationName}]，重新等待进入。");
                    break;
                }

                // normalizedTime >= 1f 并且不在过渡阶段，说明经过了一个完整的播放周期
                if ((stateInfo.normalizedTime >= 1.0f && Mathf.FloorToInt(stateInfo.normalizedTime) > 0) && !_animator.IsInTransition(animationLayer))
                {
                    if (debugMode) Debug.Log($"AnimationEventController: 动画 [{targetAnimationName}] 播放完成，准备触发事件。normalizedTime = {stateInfo.normalizedTime}");
                    
                    // 触发 Unity 事件
                    onAnimationComplete?.Invoke();

                    // 为了防止在同一帧/状态内重复触发，等待动画切走，或者等它重新播放
                    if (debugMode) Debug.Log($"AnimationEventController: 等待动画状态重置或切换以避免重复触发...");
                    
                    int currentLoop = Mathf.FloorToInt(stateInfo.normalizedTime);
                    
                    while (true)
                    {
                        yield return null;
                        AnimatorStateInfo waitState = _animator.GetCurrentAnimatorStateInfo(animationLayer);
                        
                        if (!waitState.IsName(targetAnimationName) || 
                            _animator.IsInTransition(animationLayer) || 
                            Mathf.FloorToInt(waitState.normalizedTime) > currentLoop || 
                            waitState.normalizedTime < currentLoop)
                        {
                            break;
                        }
                    }
                    break;
                }
                yield return null;
            }

            // 如果不循环监控，则结束整个协程
            if (!loopMonitoring)
            {
                if (debugMode) Debug.Log($"AnimationEventController: 监控结束（单次模式）。");
                break;
            }
            
            if (debugMode) Debug.Log($"AnimationEventController: 开启新一轮的循环监控。");
            yield return null;
        }

        _isMonitoring = false;
        _monitorCoroutine = null;
    }

    /// <summary>
    /// 停止当前的监控（防止意外触发）
    /// </summary>
    public void StopMonitoring()
    {
        if (debugMode) Debug.Log("AnimationEventController: 被调用停止监控。");
        
        if (_monitorCoroutine != null)
        {
            StopCoroutine(_monitorCoroutine);
            _monitorCoroutine = null;
        }
        _isMonitoring = false;
    }
}