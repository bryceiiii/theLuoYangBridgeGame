using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ClickOysters : MonoBehaviour
{
    // 原有参数
    public bool useClick = true;
    public NPCDialog NPC;


    public GameObject popup; // 弹窗UI物体（拖拽赋值）
    public LayerMask interactiveLayer;

    // 新增：高亮相关参数（可在Inspector配置）
    public bool useHoverHighlight = true; // 是否启用悬停高亮
    public Color highlightColor = new Color(1.2f, 1.2f, 1.2f, 1f); // 高亮颜色（稍亮）
    public Color normalColor = Color.white; // 正常颜色
    private SpriteRenderer spriteRenderer; // 2D精灵渲染器（非UI物体用）
    private Image uiImage; // UI图片组件（UI物体用）
    private bool isHovering = false; // 是否正悬停在物体上

    private void Awake()
    {
        // 自动获取物体上的渲染组件（二选一，根据你的物体类型）
        spriteRenderer = GetComponent<SpriteRenderer>();
        uiImage = GetComponent<Image>();

        // 初始化颜色
        if (spriteRenderer != null) normalColor = spriteRenderer.color;
        if (uiImage != null) normalColor = uiImage.color;

        // 新增：初始化弹窗为隐藏状态
        if (popup != null)
        {
            popup.SetActive(false);
        }
        else
        {
            Debug.LogWarning("弹窗UI未赋值！请将popup预制体拖拽到SceneLoader的popup字段");
        }
    }

    private void Update()
    {
        // 新增：鼠标悬停检测（持续执行，而非仅点击）
        if (useHoverHighlight)
        {
            CheckMouseHover();
        }

        // 原有点击检测逻辑
        if (useClick && Input.GetMouseButtonDown(0))
        {
            Debug.Log("检测到鼠标左键点击");

            // 正确处理坐标（解决z轴问题）
            Vector3 mouseWorldPos3D = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos3D.z = 0;
            Vector2 mouseWorldPos = mouseWorldPos3D;

            // 发射2D射线
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, interactiveLayer);

            if (hit)
            {
                Debug.Log($"击中物体：{hit.collider.gameObject.name}");
                if (hit.collider.gameObject == this.gameObject)
                {
                    Debug.Log("击中当前物体，执行交互逻辑");
                    HandleInteraction();
                }
                else
                {
                    Debug.Log($"击中的是{hit.collider.gameObject.name}，不是当前物体");
                }
            }
            else
            {
                Debug.Log("未击中任何2D物体");
            }
        }
    }

    // 新增：检测鼠标悬停并处理高亮+弹窗显示
    private void CheckMouseHover()
    {
        // 1. 转换鼠标坐标（和点击逻辑一致）
        Vector3 mouseWorldPos3D = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos3D.z = 0;
        Vector2 mouseWorldPos = mouseWorldPos3D;

        // 2. 发射2D射线检测悬停
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, interactiveLayer);

        if (hit && hit.collider.gameObject == this.gameObject)
        {
            // 鼠标悬停在物体上：高亮 + 显示弹窗
            if (!isHovering) // 避免重复设置
            {
                isHovering = true;
                SetHighlight(true);
                ShowPopup(true); // 显示弹窗
                Debug.Log("鼠标悬停在物体上，高亮+显示弹窗");
            }
        }
        else
        {
            // 鼠标离开物体：恢复原色 + 隐藏弹窗
            if (isHovering)
            {
                isHovering = false;
                SetHighlight(false);
                ShowPopup(false); // 隐藏弹窗
                Debug.Log("鼠标离开物体，恢复原色+隐藏弹窗");
            }
        }
    }

    // 新增：设置高亮/恢复原色
    private void SetHighlight(bool isHighlight)
    {
        if (spriteRenderer != null)
        {
            // 非UI的2D精灵（如场景中的道具、按钮）
            spriteRenderer.color = isHighlight ? highlightColor : normalColor;
        }
        else if (uiImage != null)
        {
            // UI图片（如Canvas中的按钮）
            uiImage.color = isHighlight ? highlightColor : normalColor;
        }
        else
        {
            Debug.LogWarning("物体没有SpriteRenderer或Image组件，无法高亮");
        }
    }

    // 新增：显示/隐藏弹窗UI
    private void ShowPopup(bool isShow)
    {
        if (popup != null)
        {
            popup.SetActive(isShow);
        }
    }


    // 原有交互逻辑
    private void HandleInteraction()
    {

        NPC.DisplayDialog();

    }
}
