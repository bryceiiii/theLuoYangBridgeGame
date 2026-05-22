using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// NPC交互脚本：玩家进入触发区+按空格触发逻辑
/// 挂载在NPC身上使用
/// </summary>
public class NPCInteract : MonoBehaviour
{
    [Header("基础设置")]
    [Tooltip("玩家标签(默认Player)")]
    public string playerTag = "Player";
    [Tooltip("交互提示文本(按E/空格交互)")]
    public GameObject tipTextpanel;
    public NPCChat npcChat; // 可选：关联NPC对话组件
    public TalkNPCDialog talkNPCDialog; // npc对话内容
    [Header("交互开关")]
    [Tooltip("是否可以交互")]
    public bool canInteract = true;
    [Tooltip("是否只触发一次")]
    public bool onlyTriggerOnce = true;
    public Button TalkPanelButton; // 对话面板上的按钮
    public GameObject continueButton; // 对话面板上的继续按钮
    public GameObject DisplayDialogContinueButton; // DisplayDialog继续按钮
    // 私有变量
    private bool isPlayerInRange; // 玩家是否在触发区内
    private bool hasTriggered;    // 是否已经触发过
    private bool isContinueButtonBound = false; // 是否已为 continueButton 绑定过事件

    // ========================
    // 触发区域检测（2D游戏）
    // ========================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            UIManager.Instance.talkUpdateisPaused = true;
            isPlayerInRange = true;
            // 显示交互提示
            if (tipTextpanel != null) tipTextpanel.gameObject.SetActive(true);
            // 显示对话按钮
            if (TalkPanelButton != null) TalkPanelButton.interactable = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            UIManager.Instance.talkUpdateisPaused = false;
            if (TalkPanelButton != null) TalkPanelButton.interactable = true;
            isPlayerInRange = false;
            // 隐藏交互提示
            if (tipTextpanel != null) tipTextpanel.gameObject.SetActive(false);
            if (continueButton != null) continueButton.SetActive(false);
        }
    }

    // ========================
    // 按键检测（Update每帧监听）
    // ========================
    private void Update()
    {
        // 条件：玩家在区域内 + 可交互 + 没触发过 + 按下空格
        if (isPlayerInRange && canInteract && !hasTriggered && Input.GetKeyDown(KeyCode.Space))
        {
            
            OnInteract();
            GameManager.Instance.ZoomCamera.Play();
        }
    }

    // ========================
    // 核心交互逻辑（在这里写你的功能）
    // ========================
    private void OnInteract()
    {

        DisplayDialogContinueButton.SetActive(false); // 隐藏DisplayDialog继续按钮
        if (this.name=="万阿福")
            GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(GameManager.Instance.npc.Character[3].transform, -1, GameManager.Instance.npc.NormalOffset);
        else
        {
            GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(GameManager.Instance.npc.Character[4].transform, -1, GameManager.Instance.npc.NormalOffset);
        }
        // 1. 如果只触发一次，锁定交互
        if (onlyTriggerOnce)
        {
            hasTriggered = true;
            canInteract = false;
        }

        // 2. 隐藏提示
        if (tipTextpanel != null) tipTextpanel.gameObject.SetActive(false);

        // ========================
        // 👇👇👇 在这里写你的触发逻辑 👇👇👇
        // ========================
        Debug.Log("玩家与NPC交互成功！");

        // 第一次交互时，清除 continueButton 的所有绑定并绑定 talkNPCDialog.DisplayDialog()
        if (!isContinueButtonBound && continueButton != null)
        {
            var btn = continueButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                if (talkNPCDialog != null)
                {
                    btn.onClick.AddListener(() => talkNPCDialog.DisplayDialog());
                    isContinueButtonBound = true;
                }
                else
                {
                    Debug.LogWarning("NPCInteract：talkNPCDialog 未赋值，无法绑定 continueButton 的事件。");
                }
            }
            else
            {
                Debug.LogWarning("NPCInteract：continueButton 上未找到 Button 组件。");
            }
        }

        // 立即显示/开始对话
        if (talkNPCDialog != null)
        {
            talkNPCDialog.DisplayDialog();
        }
        else
        {
            Debug.LogWarning("NPCInteract：talkNPCDialog 未赋值，DisplayDialog 无法调用。");
        }

        if (continueButton != null) continueButton.SetActive(true);

        Debug.Log("交互逻辑执行完毕");
    }

    // 外部调用：启用/禁用交互
    public void SetInteractEnable(bool value)
    {
        canInteract = value;
    }
}