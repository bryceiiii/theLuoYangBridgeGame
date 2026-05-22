using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.Events;
using System.Collections;

public class StartController : MonoBehaviour
{

    // 视频播放物体(包含VideoPlayer+RawImage)
    public GameObject videoPlayerObj;
    // 视频组件
    private VideoPlayer videoPlayer;

    // 延时多久播放视频（秒）
    public float delayBeforePlay = 0.3f;

    [Header("事件设置")]
    [Tooltip("视频播放完毕并完成淡出后执行的事件")]
    public UnityEvent onVideoCompleteEvent;

    [Tooltip("是否在视频播放结束后自动切换场景")]
    public bool autoLoadScene = true;
    public string nextSceneName = "River";

    void Awake()
    {
        // 获取视频组件
        videoPlayer = videoPlayerObj.GetComponent<VideoPlayer>();
        // 视频播放完毕后触发
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    // 按钮点击调用
    public void OnStartButtonClicked()
    {
        StartCoroutine(DelayPlayVideo());
    }

    // 延时播放视频
    IEnumerator DelayPlayVideo()
    {
        // 等待延时
        yield return new WaitForSeconds(delayBeforePlay);


        // 显示视频并播放
        ActiveController.Instance.FadeInAndActivate(videoPlayerObj, 0, 0.5f);
        videoPlayer.Play();
    }

    // 视频播放完毕
    void OnVideoFinished(VideoPlayer vp)
    {
        StartCoroutine(videoDisappearCoroutine());
    }

    IEnumerator videoDisappearCoroutine()
    {
        // 等待视频播放完毕
        while (videoPlayer.isPlaying)
        {
            yield return null;
        }
        // 视频播放完毕后淡出
        ActiveController.Instance.FadeOutAndDeactivate(videoPlayerObj, 0.5f,0.3f);

        yield return new WaitForSeconds(0.5f); // 等待淡出完成
        
        // 触发播放完成的事件
        onVideoCompleteEvent?.Invoke();

        if (autoLoadScene && !string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
    
    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}