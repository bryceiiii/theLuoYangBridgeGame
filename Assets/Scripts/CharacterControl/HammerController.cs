using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MoveAndRotate2D : MonoBehaviour
{
    // ========== 移动设置 ==========
    [Header("移动设置")]
    [Tooltip("鼠标跟随灵敏度")]
    public float followSensitivity = 25f;
    [Tooltip("靠近鼠标停止距离（消除晃动）")]
    public float stopDistance = 0.1f;
    private Rigidbody2D rb2D;

    // ========== 旋转设置 ==========
    [Header("旋转设置")]
    public float rotateSpeed = 180f;
    private bool isRotating = false;
    private float targetRotation = 0f;

    // ========== 碰撞角度限制 ==========
    [Header("碰撞角度限制")]
    [Tooltip("允许碰撞的最小旋转角度（绕Z轴）")]
    public float minCollideAngle = 70f;
    [Tooltip("允许碰撞的最大旋转角度（绕Z轴）")]
    public float maxCollideAngle = 90f;

    // ========== 音效设置 ==========
    [Header("音效设置")]
    [Tooltip("碰撞播放的音效 (可在 Inspector 指定)")]
    public AudioClip hitClip;
    [Range(0f, 1f)]
    public float hitVolume = 1f;

    // 内部引用
    private Collider2D hammerCollider;
    private Camera mainCamera;
    private Vector2 targetPos; // 鼠标目标位置
    private AudioSource audioSource;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        rb2D.freezeRotation = true;
        rb2D.gravityScale = 0;
        // ✅ 关键修复：关闭运动学刚体，恢复物理碰撞
        rb2D.isKinematic = false;

        hammerCollider = GetComponent<Collider2D>();
        mainCamera = Camera.main;
        UpdateCollisionState();

        // 音频组件初始化（若未挂载则自动添加）
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void Update()
    {
        // Update只处理输入和旋转
        targetPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(0) && !isRotating && GameManager.Instance.canControlCaiXiang)
        {
            StartCoroutine(Rotate90AndBack());
        }

        UpdateCollisionState();
    }

    // ✅ 关键修复：物理移动必须放在 FixedUpdate
    private void FixedUpdate()
    {
        if (!GameManager.Instance.canControlCaiXiang)
        {
            return;
        }
        HandleMouseMovement();
    }

    // ========== 丝滑跟随 + 支持碰撞 + 无晃动 ==========
    private void HandleMouseMovement()
    {
        float distance = Vector2.Distance(transform.position, targetPos);

        // 靠近鼠标停止移动，彻底消除晃动
        if (distance > stopDistance)
        {
            // 物理平滑移动（支持碰撞，无抖动）
            Vector2 smoothPos = Vector2.MoveTowards(transform.position, targetPos, followSensitivity * Time.fixedDeltaTime);
            rb2D.MovePosition(smoothPos);
        }
        else
        {
            rb2D.velocity = Vector2.zero;
        }
    }

    // ========== 旋转逻辑（完全保留） ==========
    private IEnumerator Rotate90AndBack()
    {
        isRotating = true;
        float currentRotation = GetCurrentZAngle();
        targetRotation = currentRotation + 90f;

        while (Mathf.Abs(Mathf.DeltaAngle(GetCurrentZAngle(), targetRotation)) > 0.1f)
        {
            float newRotation = Mathf.LerpAngle(GetCurrentZAngle(), targetRotation, rotateSpeed * Time.deltaTime / 90f);
            transform.eulerAngles = new Vector3(0, 0, newRotation);
            yield return null;
        }
        transform.eulerAngles = new Vector3(0, 0, targetRotation);

        yield return new WaitForSeconds(0.5f);

        targetRotation = currentRotation;
        while (Mathf.Abs(Mathf.DeltaAngle(GetCurrentZAngle(), targetRotation)) > 0.1f)
        {
            float newRotation = Mathf.LerpAngle(GetCurrentZAngle(), targetRotation, rotateSpeed * Time.deltaTime / 90f);
            transform.eulerAngles = new Vector3(0, 0, newRotation);
            yield return null;
        }
        transform.eulerAngles = new Vector3(0, 0, targetRotation);

        isRotating = false;
    }

    // ========== 角度&碰撞逻辑（完全保留） ==========
    private float GetCurrentZAngle()
    {
        float angle = transform.eulerAngles.z;
        return angle < 0 ? angle + 360f : angle;
    }

    private bool IsAngleInCollideRange()
    {
        float currentAngle = GetCurrentZAngle();
        return currentAngle >= minCollideAngle && currentAngle <= maxCollideAngle;
    }

    private void UpdateCollisionState()
    {
        if (hammerCollider != null)
        {
            hammerCollider.enabled = IsAngleInCollideRange();
        }
    }

    // ========== 碰撞音效播放 ==========
    // 使用物理碰撞回调播放音效。仅在碰撞器允许碰撞时播放。
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 如果碰撞器当前被禁用，则不播放
        if (hammerCollider == null || !hammerCollider.enabled) return;

        // 可根据需要筛选碰撞目标（例如判断 tag 或 layer）
        // if (collision.gameObject.CompareTag("Breakable")) { ... }

        if (hitClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitClip, hitVolume);
        }
    }
}