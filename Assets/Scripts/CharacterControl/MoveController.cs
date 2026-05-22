using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 5f;

    [Header("动画设置")]
    public Animator animator;
    //bool OnceDialog;//只能对话一次
    private Rigidbody2D rb;
    private float horizontalInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.freezeRotation = true;

        // 自动获取Animator组件
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        //OnceDialog = true;
    }

    private void Update()
    {
        if (!GameManager.Instance.canControlCaiXiang)
        {
            // 失去控制时，确保输入清零并且立刻播放待机动画
            horizontalInput = 0f;
            animator.SetFloat("speed", 0f);
            return;
        }
        // 获取水平输入
        horizontalInput = Input.GetAxis("Horizontal");

        // 强制立即更新Speed参数，关闭动画机平滑
        animator.SetFloat("speed", Mathf.Abs(horizontalInput), 0f, Time.deltaTime);

    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.canControlCaiXiang)
        {
            // 失去控制时，清除水平惯性，让角色完全停在原地，但保留垂直重力下落
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }
        // 应用水平移动
        Vector2 movement = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
        rb.velocity = movement;

        // 角色翻转
        FlipCharacter();
    }

    private void FlipCharacter()
    {
        // 获取当前缩放值
        Vector3 currentScale = transform.localScale;

        if (horizontalInput > 0.1f)
        {
            // 保持 X 为正，Y、Z 不变
            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }
        else if (horizontalInput < -0.1f)
        {
            // 保持 X 为负，Y、Z 不变
            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }
    }

    public void Talk()
    {

        // 调试：方法开始执行
        Debug.Log("===== Talk() 方法开始执行 =====");

        // 1. 定义触发器筛选规则：仅检测NPC层 + 仅检测触发器
        ContactFilter2D triggerFilter = new ContactFilter2D();
        // 筛选NPC层（和原逻辑一致）
        triggerFilter.SetLayerMask(LayerMask.GetMask("NPC"));
        // 仅检测触发器（核心：忽略普通碰撞体，只认Is Trigger=true的碰撞体）
        triggerFilter.useTriggers = true;
        // 关闭碰撞矩阵检测（仅按层和触发器筛选，避免额外限制）
        triggerFilter.useLayerMask = true;

        // 2. 存储检测结果（临时数组，避免频繁创建）
        Collider2D[] hitColliders = new Collider2D[1]; // 只检测1个NPC，数组长度设1即可

        // 3. 检测半径4f的圆形区域内的触发器（替代原OverlapCircle）
        int hitCount = Physics2D.OverlapCircle(
            rb.position,       // 检测中心（玩家刚体位置）
            4f,                // 检测半径（和原逻辑一致）
            triggerFilter,     // 触发器筛选规则
            hitColliders       // 检测结果存储数组
        );

        // 调试：输出检测到的碰撞体数量
        Debug.Log("碰撞检测数量：" + hitCount);

        // 4. 检测到触发器时执行逻辑
        if (hitCount > 0) // 有检测结果才执行
        {
            Collider2D collider = hitColliders[0];
            Debug.Log("检测到碰撞物体：" + collider.gameObject.name + " | 标签：" + collider.tag);

            if (collider.tag == "NPC")
            {
                
                Debug.Log("标签匹配成功：目标是NPC");

                // --- 单次触发逻辑：如果挂了 NPCSingleUseTrigger，优先判断其 used 状态 ---
                var singleUse = collider.GetComponent<NPCSingleUseTrigger>();
                if (singleUse != null)
                {
                    if (singleUse.used)
                    {
                        Debug.Log("该 NPC 已被触发过，忽略此次对话。");
                        return;
                    }
                    else
                    {
                        // 标记为已触发（会根据配置禁用物体或禁用碰撞器）
                        singleUse.MarkUsed();
                    }
                }
                else
                {
                    // 回退策略：如果未挂组件，仍可以禁用碰撞器以实现一次性触发
                    collider.enabled = false;
                }

                if (UIManager.Instance != null)
                {
                    // 直接切换摄像机跟随目标，配合 Timeline 中的动画效果
                    GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(GameManager.Instance.npc.Character[0].transform, -1, GameManager.Instance.npc.NormalOffset);

                    GameManager.Instance.ZoomCamera.Play();
                    Debug.Log("准备执行 DisplayDialog() 对话方法");
                    UIManager.Instance.HandleDialogInput();
                }
                else
                {
                    Debug.LogError("Fishman物体上未挂载NPCDialog脚本！/ GameManager.Instance.npc 未赋值！");
                    // 兜底：恢复控制，防止玩家卡死
                    GameManager.Instance.canControlCaiXiang = true;
                }
            }
            else if (collider.tag == "TalkNPC")
            {
                
                Debug.Log("标签匹配成功：目标是TalkNPC");


                if (UIManager.Instance != null)
                {
                    Debug.Log("准备执行 TalkNPCDialog.DisplayDialog() 对话方法");
                    collider.GetComponent<TalkNPCDialog>().DisplayDialog();
                }
                else
                {

                    // 兜底：恢复控制，防止玩家卡死
                    GameManager.Instance.canControlCaiXiang = true;
                }
            }
            else
            {
                Debug.LogWarning("未检测到任何NPC碰撞体（范围4内无NPC）");
            }
        }
    }
}

