using UnityEngine;

[RequireComponent(typeof(Collider2D))] // 强制挂载2D碰撞体
public class CollisionMove : MonoBehaviour
{
    [Header("碰撞移动设置")]
    [Tooltip("碰撞后向下移动的距离（世界坐标）")]
    public float moveDownDistance = 0.8f; // 默认0.8单位
    [Tooltip("是否检测Trigger碰撞（勾选Is Trigger时启用）")]
    public bool isTrigger = false;

    [Header("碰撞特效设置（新增）")]
    [Tooltip("peng!特效预制体（拖拽赋值）")]
    public GameObject pengEffectPrefab; // 拖拽peng!预制体到这里
    [Tooltip("Hammer的标签（建议给Hammer物体设置此标签）")]
    public string hammerTag = "Hammer"; // 推荐用标签识别Hammer，比名称更灵活
    [Tooltip("特效在Hammer本地的生成坐标")]
    public Vector3 hammerRelativePos = new Vector3(-11.3999996f, -1.20000005f, 0f); // 固定相对坐标
    [Tooltip("特效停留时间（秒）")]
    public float effectStayTime = 0.5f; // 特效停留0.5秒

    // 核心标记：确保每个物体仅触发一次碰撞移动
    private bool hasCollided = false;

    // 碰撞检测（分普通碰撞/Trigger碰撞，新增Hammer判断）
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 条件：非Trigger + 未触发过 + 碰撞对象是Hammer
        if (!isTrigger && !hasCollided && IsCollisionWithHammer(collision.gameObject))
        {
            TriggerMove(collision.gameObject); // 传入Hammer物体，用于生成特效
            this.GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 条件：Trigger碰撞 + 未触发过 + 碰撞对象是Hammer
        if (isTrigger && !hasCollided && IsCollisionWithHammer(other.gameObject))
        {
            TriggerMove(other.gameObject); // 传入Hammer物体，用于生成特效
            this.GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    /// <summary>
    /// 判断碰撞对象是否是Hammer（优先用标签，兼容名称）
    /// </summary>
    private bool IsCollisionWithHammer(GameObject collisionObj)
    {
        // 优先级1：通过标签判断（推荐，避免Hammer改名失效）
        if (!string.IsNullOrEmpty(hammerTag) && collisionObj.CompareTag(hammerTag))
        {
            return true;
        }
        // 优先级2：通过物体名称判断（备用，兼容直接按名称识别）
        else if (collisionObj.name == "Hammer")
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 执行向下移动+生成特效+记录碰撞次数（核心逻辑）
    /// </summary>
    private void TriggerMove(GameObject hammerObj)
    {
        // 1. 标记为已触发，防止重复执行
        hasCollided = true;

        // 2. 世界坐标下向下移动0.8单位（2D沿Y轴负方向）
        transform.position = new Vector3(
            transform.position.x,
            transform.position.y - moveDownDistance,
            transform.position.z
        );

        // 3. 生成peng!特效（新增核心逻辑）
        SpawnPengEffect(hammerObj);

        // 4. 调用GameManager记录碰撞次数（保留原有逻辑）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCollisionCount();
        }
        else
        {
            Debug.LogError("场景中未找到GameManager！请先创建并挂载GameManager脚本");
        }

        Debug.Log($"{gameObject.name} 与Hammer碰撞后向下移动{moveDownDistance}单位，已生成特效，禁用重复触发");
    }

    /// <summary>
    /// 在Hammer的相对坐标处生成peng!特效，停留0.5秒后销毁
    /// </summary>
    private void SpawnPengEffect(GameObject hammerObj)
    {
        // 安全校验：预制体为空或Hammer物体为空时不执行
        if (pengEffectPrefab == null || hammerObj == null)
        {
            Debug.LogWarning("peng!预制体未赋值，或碰撞对象不是Hammer，跳过特效生成");
            return;
        }

        // 关键：将Hammer的本地相对坐标转换为世界坐标（避免Hammer移动导致特效位置错误）
        Vector3 effectWorldPos = hammerObj.transform.TransformPoint(hammerRelativePos);

        // 实例化特效（2D场景中Z轴设为0，避免特效被遮挡）
        GameObject effect = Instantiate(pengEffectPrefab, effectWorldPos, Quaternion.identity);
        effect.transform.position = new Vector3(effectWorldPos.x, effectWorldPos.y, 0f); // 强制Z轴为0

        // 延迟0.5秒销毁特效
        Destroy(effect, effectStayTime);

        Debug.Log($"已在Hammer相对坐标{hammerRelativePos}处生成peng!特效，将在{effectStayTime}秒后销毁");
    }
}