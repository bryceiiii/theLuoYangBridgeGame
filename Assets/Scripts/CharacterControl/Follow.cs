using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class Follow : MonoBehaviour
{
    [Header("核心跟随配置")]
    public Transform followTarget;          // 跟随目标点
    public float followDistance = 2f;       // 跟随间隔距离
    public float reactionDelay = 0.5f;      // 向左转向延迟
    public float moveSpeed = 5f;            // 移动速度
    public bool followYAxis = false;        // 是否跟随Y轴

    [Header("动画配置")]
    public string moveAnimParam = "IsMoving";
    public bool flipXForDirection = true;   // 翻转X轴实现方向
    [Tooltip("移动判断阈值（拉大此值可避免动画抖动）")]
    public float moveThreshold = 0.15f;     // 增大阈值，适配不同移动速度

    // 私有变量
    private Animator _anim;
    private SpriteRenderer _sr;
    private Vector3 _lastTargetPos;
    private float _delayTimer;
    private bool _isWaitingForTurn;
    private int _currentDirection = 1;
    // 新增：记录计算后的目标跟随位置（避免重复计算）
    private Vector3 _desiredFollowPos;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();

        if (followTarget != null)
        {
            _lastTargetPos = followTarget.position;
        }
    }

    private void FixedUpdate()
    {
        if (followTarget == null)
        {
            _anim.SetBool(moveAnimParam, false);
            return;
        }

        // 1. 检测目标的移动方向
        int targetDirection = GetTargetMoveDirection();

        // 2. 处理转向延迟逻辑
        HandleTurnDelay(targetDirection);

        // 3. 计算需要移动到的目标位置（保存到变量，方便后续判断）
        _desiredFollowPos = CalculateFollowPosition(targetDirection);

        // 4. 执行移动逻辑
        MoveToTarget(_desiredFollowPos);

        // 5. 更新动画和方向翻转（优化判断逻辑）
        UpdateAnimationAndFlip(targetDirection);

        // 6. 更新上一帧目标位置
        _lastTargetPos = followTarget.position;
    }

    /// <summary>
    /// 检测目标的移动方向（1=右，-1=左，0=静止）
    /// </summary>
    private int GetTargetMoveDirection()
    {
        float deltaX = followTarget.position.x - _lastTargetPos.x;
        return Mathf.Abs(deltaX) < 0.01f ? 0 : (deltaX > 0 ? 1 : -1);
    }

    /// <summary>
    /// 处理转向延迟（优化：延迟期间仍判断是否需要移动）
    /// </summary>
    private void HandleTurnDelay(int targetDirection)
    {
        if (targetDirection == -1 && _currentDirection != -1 && !_isWaitingForTurn)
        {
            _isWaitingForTurn = true;
            _delayTimer = reactionDelay;
        }

        if (_isWaitingForTurn)
        {
            _delayTimer -= Time.fixedDeltaTime; // 用fixedDeltaTime，匹配FixedUpdate
            if (_delayTimer <= 0)
            {
                _isWaitingForTurn = false;
                _currentDirection = targetDirection;
            }
        }
        else if (targetDirection == 1)
        {
            _currentDirection = 1;
            _isWaitingForTurn = false;
        }
    }

    /// <summary>
    /// 计算跟随者需要移动到的目标位置
    /// </summary>
    private Vector3 CalculateFollowPosition(int targetDirection)
    {
        Vector3 targetPos = followTarget.position;
        float offsetX = -_currentDirection * followDistance;
        targetPos.x += offsetX;

        if (!followYAxis)
        {
            targetPos.y = transform.position.y;
        }
        targetPos.z = transform.position.z;

        return targetPos;
    }

    /// <summary>
    /// 移动到目标位置（仅左右移动）
    /// </summary>
    private void MoveToTarget(Vector3 targetPos)
    {
        float newX = Mathf.MoveTowards(transform.position.x, targetPos.x, moveSpeed * Time.fixedDeltaTime);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    /// <summary>
    /// 优化：更新动画和精灵翻转（核心修复）
    /// </summary>
    private void UpdateAnimationAndFlip(int targetDirection)
    {
        // 修复1：直接判断「当前位置 vs 目标跟随位置」的差值（用提前计算的_desiredFollowPos）
        bool isPositionDiffEnough = Mathf.Abs(transform.position.x - _desiredFollowPos.x) > moveThreshold;
        // 修复2：补充判断「目标是否在移动」（避免目标静止但跟随者没到位时不播放动画）
        bool isTargetMoving = targetDirection != 0;

        // 最终isMoving：要么位置没到位，要么目标还在移动
        bool isMoving = isPositionDiffEnough || isTargetMoving;

        // 播放移动动画（确保参数名匹配）
        _anim.SetBool(moveAnimParam, isMoving);

        // 翻转X轴（逻辑不变）
        if (flipXForDirection && _currentDirection != 0)
        {
            _sr.flipX = _currentDirection == -1;
        }
    }

    // 场景视图绘制Gizmos，方便调试
    private void OnDrawGizmosSelected()
    {
        if (followTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(followTarget.position, 0.1f);

            Gizmos.color = Color.green;
            Vector3 gizmoPos = followTarget.position;
            gizmoPos.x -= _currentDirection * followDistance;
            gizmoPos.y = followYAxis ? gizmoPos.y : transform.position.y;
            Gizmos.DrawSphere(gizmoPos, 0.1f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(followTarget.position, gizmoPos);
        }
    }
}