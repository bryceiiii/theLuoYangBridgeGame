using System.Collections;
using UnityEngine;
using UnityEngine.Playables; // 必须加这个命名空间，否则PlayableDirector识别不了

public class PrimaryDialogControl : MonoBehaviour
{
    // 先声明变量，不在字段初始化时用this
    private PlayableDirector playAble;
    public GameObject panel;

    void Start()
    {

        // 在Start()里获取组件（这里可以用this，也可以省略）
        playAble = GameManager.Instance.GetComponent<PlayableDirector>();

        
    }

    public void GameStart()
    {
        // 延迟激活/禁用对话
        ActiveController.Instance.ActivateWithDelay(panel, 0.5f);
        ActiveController.Instance.DeactivateWithDelay(panel, 11.5f);
        // 启动协程播放Timeline
        StartCoroutine(PlayTimeLine(12f));

    }

    /// <summary>
    /// 延迟播放Timeline的协程
    /// </summary>
    private IEnumerator PlayTimeLine(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        // 用变量名playAble，调用Play()方法（大写P）
        playAble.Play();
        Debug.Log("场景开始了");
        yield return new WaitForSeconds(2f);
        UIManager.Instance.talkUpdateisPaused = false;
        GameManager.Instance.npc.DisplayDialog();

    }
}