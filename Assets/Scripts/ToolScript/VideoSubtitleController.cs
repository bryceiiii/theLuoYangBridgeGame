using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Events;

[RequireComponent(typeof(VideoPlayer))]
public class VideoSubtitleController : MonoBehaviour
{
    [Header("字幕设置")]
    [Tooltip("需要显示和隐藏的字幕物体")]
    public GameObject subtitleObject;
    
    [Tooltip("视频播放到第几秒时开始出现字幕")]
    public float subtitleAppearTime = 2f;
    
    [Tooltip("字幕渐变出现的时长（秒）")]
    public float subtitleFadeInDuration = 1f;
    
    [Tooltip("字幕完全显现后的保持时长（秒）")]
    public float subtitleKeepTime = 2f;
    
    [Tooltip("字幕渐变消失的时长（秒）")]
    public float subtitleFadeOutDuration = 1f;

    [Header("视频结束设置")]
    [Tooltip("视频结束时自身渐变消失的时长（秒）")]
    public float videoFadeOutDuration = 1f;
    
    [Tooltip("视频播放完成后执行的事件")]
    public UnityEvent onVideoFinished;

    private VideoPlayer _videoPlayer;
    private bool _hasTriggeredSubtitle = false;

    private void Awake()
    {
        _videoPlayer = GetComponent<VideoPlayer>();
        // 注册视频播放结束事件
        _videoPlayer.loopPointReached += OnVideoFinished;
        
        // 初始化时先将字幕隐藏，确保随后的渐变能正常起效
        if (subtitleObject != null)
        {
            subtitleObject.SetActive(false);
        }
    }

    private void Update()
    {
        // 监听视频进度，到达指定时间时触发字幕的出现和消失流程
        if (!_hasTriggeredSubtitle && _videoPlayer.isPlaying)
        {
            if (_videoPlayer.time >= subtitleAppearTime)
            {
                _hasTriggeredSubtitle = true;
                TriggerSubtitleFlow();
            }
        }
    }

    private void TriggerSubtitleFlow()
    {
        if (subtitleObject == null) return;

        // 1. 立即开始渐变出现（延迟 0 秒）
        ActiveController.Instance.FadeInAndActivate(subtitleObject, 0f, subtitleFadeInDuration);
        
        // 2. 计算触发淡出的等待时间 = 淡入所需时间 + 设定保持的时间
        float fadeOutStartDelay = subtitleFadeInDuration + subtitleKeepTime;
        
        // 3. 达到延迟时间后，开始执行淡出并最终失活
        ActiveController.Instance.FadeOutAndDeactivate(subtitleObject, fadeOutStartDelay, subtitleFadeOutDuration);
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        // 视频结束，利用 ActiveController 淡出自身物体（本脚本挂载的物体）
        ActiveController.Instance.FadeOutAndDeactivate(gameObject, 0f, videoFadeOutDuration);
        
        // 执行允许在面板挂载的 Unity 事件
        onVideoFinished?.Invoke();
    }

    private void OnDestroy()
    {
        if (_videoPlayer != null)
        {
            _videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}