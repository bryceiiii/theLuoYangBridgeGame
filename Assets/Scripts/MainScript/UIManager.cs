using System;
using GameDialog;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // 公开事件：当 ShowDialog 被调用且对话者名字发生改变时（会传入 oldName, newName）
    public static event Action<string, string> OnDialogNameChanged;

    public GameObject TalkPanelGo;
    public Image characterImage;
    public Sprite[] characterSprtes;
    public Text nameText;
    public Text contentText;
    public GameObject[] GuiderUI;

    private string currentDialogContent;
    private string currentDialogName;
    private bool canNextDialog = true;
    private PlayerMovement2D moveController;
    public bool gameCountdowning = false;
    public bool talkUpdateisPaused = false;
    void Awake()
    {
        Instance = this;
        moveController = FindAnyObjectByType<PlayerMovement2D>();
        Debug.Log("UIManager 初始化完成");
    }

    private void Update()
    {
        if (talkUpdateisPaused)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            if (moveController != null && GameManager.Instance.canControlCaiXiang)
            {
                canNextDialog = true;
                moveController.Talk();
                
                
            }
            else if (GameManager.Instance.canControlCaiXiang || gameCountdowning)
            {
                return;
            }
            else
            {
                Debug.Log("============ 检测到按键：空格/回车 ============");
                HandleDialogInput();
            }
        }
    }

    public void HandleDialogInput()
    {
        if (!canNextDialog)
        {
            SkipTypeWriter();
            canNextDialog = true;
            //DialogAudioPlayer.Instance.StopAudios();
            Debug.Log("状态：第一次按键 → 跳过打字");
        }
        else
        {
            Debug.Log("状态：第二次按键 → 切换下一句对话");
            DialogAudioPlayer.Instance.StopAudios();
            GameManager.Instance.npc.DisplayDialog();
            canNextDialog = false;
        }
    }

    private void SkipTypeWriter()
    {
        Debug.Log("执行跳过打字，当前缓存内容：" + currentDialogContent);

        if (contentText == null)
        {
            Debug.LogError("contentText 文本组件为空！");
            return;
        }

        TextTypeWriter typeWriter = contentText.GetComponent<TextTypeWriter>();
        if (typeWriter != null)
        {
            typeWriter.SkipTypeWriter(currentDialogContent);
        }
        else
        {
            contentText.text = currentDialogContent;
        }
    }

    public void ShowDialog(string content = null, string name = null)
    {
        // 先停止上一段音频
        DialogAudioPlayer.Instance.StopAudios();

        if (string.IsNullOrEmpty(content))
        {
            Debug.Log("关闭对话面板");
            TalkPanelGo.SetActive(false);
            GameManager.Instance.canControlCaiXiang = true;
            return;
        }

        // 记录旧名字以便触发重命名事件（oldName 可能为 null 或空）
        string oldName = currentDialogName;
        currentDialogContent = content;
        currentDialogName = name;
        Debug.Log($"显示新对话：【{name}】：{content}");

        GameManager.Instance.canControlCaiXiang = false;
        TalkPanelGo.SetActive(true);

        int characterOrder = CharacterOrderManager.GetCharacterOrder(name);
        if (characterOrder >= 0 && characterOrder < characterSprtes.Length)
        {
            characterImage.sprite = characterSprtes[characterOrder];
            characterImage.SetNativeSize();
        }

        // 启动打字机
        TextTypeWriter typeWriter = contentText.GetComponent<TextTypeWriter>();
        if (typeWriter != null)
        {
            
            typeWriter.StartTypeWriter(content);
        }
        else
        {
            contentText.text = content;
        }

        nameText.text = name;
        canNextDialog = false;
        Debug.Log("重置状态：等待第一次按键跳过打字");

        // 播放声音（保持原逻辑）
        if (GameManager.Instance.npc != null&&!talkUpdateisPaused)
        {
            
            var infoList = GameManager.Instance.npc.dialogInfoList;
            int diaIdx = GameManager.Instance.dialogInfoIndex;
            int contentIdx = GameManager.Instance.npc.contentIndex;
            if (contentIdx < 0) contentIdx = 0;

            if (diaIdx >= 0 && diaIdx < infoList.Count)
            {
                var group = infoList[diaIdx];
                if (contentIdx >= 0 && contentIdx < group.infos.Count)
                {
                    var info = group.infos[contentIdx];
                    DialogAudioPlayer.Instance.PlayAudios(info.audios);
                }
            }
        }

        // 触发对话名变化事件（外部订阅者负责判断是否为“切换”，此处始终发出 old->new）
        OnDialogNameChanged?.Invoke(oldName, currentDialogName);
    }

 
}