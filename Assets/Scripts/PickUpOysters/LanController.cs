using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 新增：场景管理命名空间（用于重启游戏）

public class WanController : MonoBehaviour
{
    public int health;//健康值
    public int score;//分数
    public Slider healthSlider;//血条slider
    public Text tmpScore;//分数
    public NPCDialog nPC;
    [Header("移动设置")]
    public float moveSpeed = 5f; // 左右移动速度
    public float leftLimit = -4f; // 左移最大边界
    public float rightLimit = 4f; // 右移最大边界

    [Header("Sprite替换设置")]
    public SpriteRenderer spriteRenderer; // 要替换Sprite的组件（父）
    public Sprite health7Sprite; // 血量5~7时显示的Sprite
    public Sprite health5Sprite; // 血量2~5时显示的Sprite
    public Sprite health2Sprite; // 血量≤2时显示的Sprite

    // 只需为一个子物体设置对应的 sprite
    public SpriteRenderer childSpriteRenderer;
    public Sprite childHealth7Sprite;
    public Sprite childHealth5Sprite;
    public Sprite childHealth2Sprite;

    private bool isGameRestarting = false; // 防止重复触发重启的标志位

    void Start()
    {
        healthSlider.maxValue = health;//初始化血条的最大值
        healthSlider.value = health;//初始化血条

        // 初始化时检查血量
        CheckHealthAndChangeSprite();
    }

    void Update()
    {
        if (!GameManager.Instance.canControlCaiXiang)
        {
            return;
        }

        // A/D键控制左右移动
        MoveByADKey();

            // 检测血量是否为0，触发重启
        CheckHealthZeroAndRestart();
        

    }

    // 左右移动核心方法
    private void MoveByADKey()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float moveDistance = horizontalInput * moveSpeed * Time.deltaTime;

        Vector3 newPosition = transform.position;
        newPosition.x += moveDistance;
        newPosition.x = Mathf.Clamp(newPosition.x, leftLimit, rightLimit);

        transform.position = newPosition;
    }

    // 检查血量并替换Sprite（含5~7区间逻辑）
    private void CheckHealthAndChangeSprite()
    {
        if (spriteRenderer == null)
        {
            Debug.LogWarning("未赋值SpriteRenderer组件！");
            return;
        }

        // 选择要应用的 Sprite（父）
        Sprite chosen = null;

        // 5~7区间（含7、>5）
        if (health > 5 && health <= 7 && health7Sprite != null)
        {
            chosen = health7Sprite;
            Debug.Log($"血量为{health}（5~7区间），替换为7的Sprite");
        }
        // 2~5区间（含5、>2）
        else if (health > 2 && health <= 5 && health5Sprite != null)
        {
            chosen = health5Sprite;
            Debug.Log($"血量为{health}（2~5区间），替换为5的Sprite");
        }
        // ≤2（含2）
        else if (health <= 2 && health2Sprite != null)
        {
            chosen = health2Sprite;
            Debug.Log($"血量为{health}（≤2），替换为2的Sprite");
        }

        // 为子物体选择对应的 Sprite（与上面父级对应）
        Sprite chosenChild = null;
        if (health > 5 && health <= 7)
            chosenChild = childHealth7Sprite;
        else if (health > 2 && health <= 5)
            chosenChild = childHealth5Sprite;
        else if (health <= 2)
            chosenChild = childHealth2Sprite;

        // 应用到父和指定的单个子 SpriteRenderer
        if (chosen != null)
        {
            spriteRenderer.sprite = chosen;

            if (childSpriteRenderer != null && chosenChild != null)
            {
                childSpriteRenderer.sprite = chosenChild;
            }
        }
    }

    // 新增：检测血量为0，重新开始游戏
    private void CheckHealthZeroAndRestart()
    {
        // 防止重复触发（比如血量0后一直调用加载场景）
        if (health < 0 && !isGameRestarting)
        {
            isGameRestarting = true; // 标记为正在重启
            Debug.Log("血量为0，重新开始游戏！");
            nPC.DisplayDialog();//触发对话
            // 加载当前场景（即重新开始游戏）
            // SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            // 可选：添加延迟重启（比如等待1秒，让玩家看到血量为0的提示）
            if (nPC.contentIndex == 1)//提示游戏失败
            {
                StartCoroutine(RestartGameAfterDelay(2.5f));
            }
           
        }
    }

    // 协程：延迟重启游戏（可选，体验更好）
    private IEnumerator RestartGameAfterDelay(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        // 加载当前激活的场景（重新开始）
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private IEnumerator WinDelay(float delayTime)
    {
        CountdownController.instance.ShowGameVictory();
        yield return new WaitForSeconds(delayTime);
        //游戏胜利
        SceneManager.LoadScene("OysterHouse2");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            Debug.Log("接受到物体");
            var objectController = collision.gameObject.GetComponent<ObjectController>();

            if (objectController != null)
            {
                var objHealth = objectController.health;
                var objScore = objectController.score;

                // 更新分数与血量（注意：如果是扣血，这里要改为 health -= objHealth）
                score += objScore;
                health += objHealth; // 若为扣血场景，改为 health -= objHealth;
                healthSlider.value = health;
                tmpScore.text = "牡蛎数：" + score;

                // 血量变化后检查Sprite和重启逻辑
                CheckHealthAndChangeSprite();

                //// 销毁碰撞物体
                //Destroy(objectController.gameObject);
            }
            else
            {
                Debug.LogWarning("碰撞物体未挂载ObjectController脚本，无法处理交互");
            }
        }
        if (score == 10)
        {
            StartCoroutine(WinDelay(3f));
        }
    }

}