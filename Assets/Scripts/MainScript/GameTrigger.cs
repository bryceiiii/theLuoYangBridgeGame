using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 角色进入指定区域时自动播放Timeline
/// 新增：dragNum达到10时，延迟显示图片→关闭图片→播放Timeline
/// 【修复】兼容淡入淡出脚本，无逻辑冲突
/// </summary>
public class TimelineTrigger : MonoBehaviour
{
    [Header("Timeline控制组件")]
    public PlayableDirector playableDirector;
    public PlayableDirector RiverDialogEnd;

    [Header("触发配置")]
    public string playerTag = "Player";

    [Header("图片显示配置")]
    public Image targetImage;
    public float delayBeforeShowImage = 1f;

    [Header("淡入淡出脚本关联")]
    public UIFadeAutoShow uiFadeScript; // 拖入Image上的渐变脚本

    public NPCDialog nPC;
    private bool isTimelinePlayed = false;
    private bool isImageSequenceTriggered = false;
    public int dragNum = 0;

    public static TimelineTrigger instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化隐藏（交给渐变脚本控制，不冲突）
        if (targetImage != null)
        {
            targetImage.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag) && !isTimelinePlayed && playableDirector != null)
        {
            playableDirector.Play();
            isTimelinePlayed = true;
            Debug.Log("角色进入区域，开始播放Timeline！");
        }
    }

    private void Update()
    {
        if (dragNum == 10 && !isImageSequenceTriggered)
        {
            StartCoroutine(ShowImageThenPlayTimeline());
            isImageSequenceTriggered = true;
        }
    }

    private IEnumerator ShowImageThenPlayTimeline()
    {
        //targetImage.gameObject.SetActive(true);//意外
        // 空值校验
        if (targetImage == null || playableDirector == null)
        {
            Debug.LogWarning("组件未赋值！", this);
            yield break;
        }

        // 第一步：延迟等待
        yield return new WaitForSeconds(delayBeforeShowImage);
        Debug.Log("延迟结束，显示图片（渐变）");

        // 🔥 核心修复：调用渐变脚本激活图片（自动淡入+淡出）
        if (uiFadeScript != null)
        {
            targetImage.gameObject.SetActive(true);
        }

        // 🔥 等待渐变脚本自动完成：淡入 → 显示 → 淡出 → 隐藏
        // 等待时间 = 淡入时间 + 显示时长 + 淡出时间（和渐变脚本参数一致）
        yield return new WaitForSeconds(2 * uiFadeScript.fadeDuration + uiFadeScript.showDuration);

        Debug.Log("图片渐变结束，播放Timeline");
        // 播放Timeline
        playableDirector.Play();
        isTimelinePlayed = true;

        yield return new WaitForSeconds(4);
        nPC.DisplayDialog();
    }

    private void OnValidate()
    {
        if (playableDirector == null)
            Debug.LogWarning("请分配Playable Director！", this);
        if (targetImage == null)
            Debug.LogWarning("请分配Image！", this);
    }
}