using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ShipController : MonoBehaviour
{
    [Header("基础移动")]
    public float moveSpeed = 2f;
    public float boostSpeed = 5f;
    private float currentSpeed;

    [Header("🔥 UI 延时设置（全面板可调）")]
    [Tooltip("碰撞后等待多久才弹出UI")]
    public float delayBeforeShowUI = 0.5f;
    [Tooltip("UI显示多久后自动隐藏")]
    public float uiShowDuration = 2f;

    [Header("失败设置")]
    public GameObject failUI;
    [Tooltip("UI隐藏后，等待多久重置场景")]
    public float resetSceneDelay = 1f;

    [Header("成功设置")]
    public GameObject successUI;

    private bool isGameOver = false;
    private Rigidbody2D rb;
    TidalMovement tidal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;

        // 初始隐藏所有UI
        if (failUI != null) failUI.SetActive(false);
        if (successUI != null) successUI.SetActive(false);
        tidal = FindAnyObjectByType<TidalMovement>();
    }

    void Update()
    {
        if (isGameOver) return;
        // 空格加速逻辑
        currentSpeed = Input.GetKey(KeyCode.Space) ? boostSpeed : moveSpeed;
    }

    void FixedUpdate()
    {
        if (isGameOver) return;
        // 自动向右行驶
        rb.velocity = new Vector2(currentSpeed, rb.velocity.y);
    }

    // 碰撞障碍物 → 游戏失败
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;
        GameOverFail();
    }

    // 碰撞触发器 → 游戏成功
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;
        GameOverSuccess();
    }

    // 失败逻辑
    void GameOverFail()
    {
        isGameOver = true;
        tidal.StopMove();
        rb.velocity = Vector2.zero;
        // 启动失败UI协程（延时显示→隐藏→重置场景）
        StartCoroutine(FailUICoroutine());
    }

    // 成功逻辑
    void GameOverSuccess()
    {
        isGameOver = true;
        rb.velocity = Vector2.zero;
        tidal.StopMove();
        // 启动成功UI协程（延时显示→隐藏）
        StartCoroutine(SuccessUICoroutine());
    }

    // 失败UI协程：延时弹出 → 自动隐藏 → 重置场景
    IEnumerator FailUICoroutine()
    {
        // 1. 等待延时后显示失败UI
        yield return new WaitForSeconds(delayBeforeShowUI);
        if (failUI != null) failUI.SetActive(true);

        // 2. 显示一段时间后隐藏UI
        yield return new WaitForSeconds(uiShowDuration);
        if (failUI != null) failUI.SetActive(false);

        // 3. UI隐藏后，延时重置场景
        yield return new WaitForSeconds(resetSceneDelay);
        ResetGameScene();
    }

    // 成功UI协程：延时弹出 → 自动隐藏（不重置）
    IEnumerator SuccessUICoroutine()
    {
        // 1. 等待延时后显示成功UI
        yield return new WaitForSeconds(delayBeforeShowUI);
        if (successUI != null) successUI.SetActive(true);

        // 2. 核心：将船自身移到场景根节点
        transform.SetParent(null, true);
        Debug.Log("✅ 船已移动到场景根节点");

        // 3. 显示一段时间后隐藏UI
        yield return new WaitForSeconds(uiShowDuration);
        if (successUI != null) successUI.SetActive(false);
        Debug.Log("🎉 游戏成功！UI已隐藏");
        yield return new WaitForSeconds(1.5f);
        //游戏场景切换到架起桥梁
        SceneManager.LoadScene("BrideSettle");
    }

    // 重置场景方法
    void ResetGameScene()
    {
        // 重置游戏状态
        if (GameStateManager.Instance != null)
            GameStateManager.Instance.ResetGame();

        // 重载当前场景
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}