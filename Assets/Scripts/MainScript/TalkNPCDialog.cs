using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class TalkNPCDialog : MonoBehaviour
{
    
    // 【核心修复】Unity 仅支持这种纯可序列化结构
    [System.Serializable]
    public class DialogGroup
    {
        public List<DialogInfo> infos; // 用List代替数组，面板可编辑
    }

    // 现在这个列表在面板里 100% 可以编辑！
    public List<DialogGroup> dialogInfoList;
    public GameObject AskPanel;
    public GameObject DisplayDialogContinueButton;//DisplayDialog继续按钮

    public int contentIndex;
    public int num = 0;
    public int dialogInfoIndex = 0;
    // 持有延时协程引用，便于外部取消（如果存在多个并发需求可改为 List<Coroutine>）
    private Coroutine _delayedDisplayCoroutine;

    void Start()
    {
        contentIndex = 0;
    }

    /// <summary>
    /// 外部调用：延迟触发 DisplayDialog。
    /// 返回正在运行的 Coroutine 引用（delay<=0 时立即执行并返回 null）。
    /// 可通过 CancelDelayedDisplay 取消该协程。
    /// </summary>
    public Coroutine InvokeDisplayDialogDelayed(float delaySeconds)
    {
        // 立即触发的快速路径
        if (delaySeconds <= 0f)
        {
            DisplayDialog();
            return null;
        }

        // 如果已有正在运行的延时协程，先取消（按需可改为允许并发）
        if (_delayedDisplayCoroutine != null)
        {
            StopCoroutine(_delayedDisplayCoroutine);
            _delayedDisplayCoroutine = null;
        }

        _delayedDisplayCoroutine = StartCoroutine(InvokeDisplayDialogCoroutine(delaySeconds));
        return _delayedDisplayCoroutine;
    }


    private IEnumerator InvokeDisplayDialogCoroutine(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);

        // 协程结束前可能已被取消或对象销毁，做二次校验
        _delayedDisplayCoroutine = null;
        if (this == null || gameObject == null) yield break;

        DisplayDialog();
    }

    public void DisplayDialog()
    {
        if (dialogInfoIndex > 100) return;

        // 安全获取当前对话组
        if (dialogInfoIndex >= dialogInfoList.Count) return;
        var currentGroup = dialogInfoList[dialogInfoIndex].infos;

        // 自动跳过空对话组
        if (currentGroup == null || currentGroup.Count == 0)
        {
            Debug.LogWarning($"跳过空对话组：{dialogInfoIndex}");
            dialogInfoIndex++;
            contentIndex = 0;
            DisplayDialog();
            return;
        }
        if (contentIndex == 2)
        {            
            AskPanel.SetActive(true);
            
        }

        // 对话组结束逻辑
        if (contentIndex >= currentGroup.Count)
        {
            if (dialogInfoIndex == 100) { }
            else if (dialogInfoIndex == 0 && contentIndex >= currentGroup.Count)
            {
                DisplayDialogContinueButton.SetActive(true);//显示DisplayDialog继续按钮
                GameManager.Instance.RiverDialogEnd.Play();
                GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(GameManager.Instance.npc.Character[0].transform, -1, GameManager.Instance.npc.ZoomOffset);//索引无效，可以用参数
                AskPanel.SetActive(false);
            }
            else
            {
                dialogInfoIndex++;
            }

            contentIndex = 0;
            UIManager.Instance.ShowDialog();
            GameManager.Instance.canControlCaiXiang = true;
        }
        else
        {
            DialogInfo dialogInfo = currentGroup[contentIndex];
            UIManager.Instance.ShowDialog(dialogInfo.content, dialogInfo.name);
            contentIndex++;
        }
        num++;
        Debug.Log("第" + num + "次触发TalkDialog");
    }

    public void SetContentIndex()
    {
        contentIndex = dialogInfoList[dialogInfoIndex].infos.Count;
    }

    public void ShowCurrentDialog()
    {
        DialogInfo dialogInfo = dialogInfoList[dialogInfoIndex].infos[contentIndex];
        UIManager.Instance.ShowDialog(dialogInfo.content, dialogInfo.name);
    }
    /// <summary>
    /// 修改地图地标的跳转场景名（加固空判断，避免空引用）
    /// </summary>
    
    

}

