using UnityEngine;

/// <summary>
/// 2D角色专用：同步父物体的Sprite FlipX + 位置 + 动画参数
/// 挂载到子物体（人物）上，父物体需有SpriteRenderer组件
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class SpriteSyncWithParent : MonoBehaviour
{
    [Header("同步设置")]
    public bool syncPosition = true;       // 同步位置（必开）
    public bool syncFlipX = true;          // 同步父物体Sprite FlipX（核心）
    public bool syncAnimatorParams = true; // 同步动画参数
    [Tooltip("2D游戏锁定Z轴防偏移")]
    public bool lockZAxis = true;          // 锁定Z轴

    // 缓存组件（仅初始化一次，无重复开销）
    private Transform _selfTrans;
    private Transform _parentTrans;
    private Animator _selfAnimator;
    private SpriteRenderer _selfSprite;    // 子物体SpriteRenderer
    private SpriteRenderer _parentSprite;  // 父物体SpriteRenderer

    private void Awake()
    {
        // 缓存自身核心组件
        _selfTrans = transform;
        _selfAnimator = GetComponent<Animator>();
        _selfSprite = GetComponent<SpriteRenderer>();

        // 缓存父物体
        _parentTrans = _selfTrans.parent;
        if (_parentTrans == null)
        {
            Debug.LogWarning($"[{gameObject.name}] 无父物体，同步脚本禁用！");
            enabled = false;
            return;
        }

        // 缓存父物体SpriteRenderer（核心：同步flipX的关键）
        _parentSprite = _parentTrans.GetComponent<SpriteRenderer>();
        if (syncFlipX && _parentSprite == null)
        {
            Debug.LogWarning($"[{gameObject.name}] 父物体无SpriteRenderer，关闭FlipX同步！");
            syncFlipX = false;
        }

        // 自动关联父物体Animator（动画同步用）
        if (syncAnimatorParams && _parentTrans.GetComponent<Animator>() == null)
        {
            Debug.LogWarning($"[{gameObject.name}] 父物体无Animator，关闭动画参数同步！");
            syncAnimatorParams = false;
        }
    }

    // LateUpdate：避免父物体状态未更新导致的同步延迟/抖动
    private void LateUpdate()
    {
        // 1. 同步位置
        if (syncPosition) SyncPosition();

        // 2. 同步Sprite FlipX（核心新增）
        if (syncFlipX) SyncFlipX();

        // 3. 同步动画参数
        if (syncAnimatorParams) SyncAnimatorParams();
    }

    /// <summary>
    /// 同步位置到父物体（2D优化）
    /// </summary>
    private void SyncPosition()
    {
        Vector3 targetPos = _parentTrans.position;
        if (lockZAxis) targetPos.z = _selfTrans.position.z; // 2D锁定Z轴
        _selfTrans.position = targetPos;
    }

    /// <summary>
    /// 核心：同步父物体SpriteRenderer的flipX状态
    /// </summary>
    private void SyncFlipX()
    {
        // 实时同步父物体的flipX → 子物体的flipX
        _selfSprite.flipX = _parentSprite.flipX;
    }

    /// <summary>
    /// 同步父物体动画参数
    /// </summary>
    private void SyncAnimatorParams()
    {
        Animator parentAnimator = _parentTrans.GetComponent<Animator>();
        if (parentAnimator == null || _selfAnimator == null) return;

        // 同步所有动画参数（布尔/浮点/整数/触发）
        foreach (AnimatorControllerParameter param in parentAnimator.parameters)
        {
            switch (param.type)
            {
                case AnimatorControllerParameterType.Bool:
                    _selfAnimator.SetBool(param.name, parentAnimator.GetBool(param.name));
                    break;
                case AnimatorControllerParameterType.Float:
                    _selfAnimator.SetFloat(param.name, parentAnimator.GetFloat(param.name));
                    break;
                case AnimatorControllerParameterType.Int:
                    _selfAnimator.SetInteger(param.name, parentAnimator.GetInteger(param.name));
                    break;
                case AnimatorControllerParameterType.Trigger:
                    if (parentAnimator.GetCurrentAnimatorStateInfo(0).IsName(param.name))
                    {
                        _selfAnimator.SetTrigger(param.name);
                    }
                    break;
            }
        }
    }

    /// <summary>
    /// 手动强制同步（父物体状态突变时调用）
    /// </summary>
    public void SyncImmediately()
    {
        if (syncPosition) SyncPosition();
        if (syncFlipX) SyncFlipX();
        if (syncAnimatorParams) SyncAnimatorParams();
    }
}