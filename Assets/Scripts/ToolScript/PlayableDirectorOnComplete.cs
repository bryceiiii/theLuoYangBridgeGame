using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Events;

[RequireComponent(typeof(PlayableDirector))]
public class PlayableDirectorDelayInvoker : MonoBehaviour
{
    [Tooltip("若为空，脚本会尝试从同一物体获取 PlayableDirector")]
    public PlayableDirector director;

    [Tooltip("PlayableDirector 播放停止后等待的秒数")]
    public float delaySeconds = 1f;

    [Tooltip("延时结束后要调用的方法（在 Inspector 中配置）")]
    public UnityEvent onDelayComplete;

    private void Reset()
    {
        // Reset 时自动关联同一物体上的 PlayableDirector
        director = GetComponent<PlayableDirector>();
    }

    private void OnEnable()
    {
        if (director == null) director = GetComponent<PlayableDirector>();
        if (director != null) director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        if (director != null) director.stopped -= OnDirectorStopped;
    }

    private void OnDirectorStopped(PlayableDirector pd)
    {
        // 只响应我们关心的 PlayableDirector
        if (pd != director) return;

        // 如果无需延时直接触发
        if (delaySeconds <= 0f)
        {
            onDelayComplete?.Invoke();
            return;
        }

        StartCoroutine(DelayedInvokeCoroutine());
    }

    private IEnumerator DelayedInvokeCoroutine()
    {
        yield return new WaitForSeconds(delaySeconds);
        onDelayComplete?.Invoke();
    }

    // 可由代码主动调用：在指定秒后触发 onDelayComplete
    public void InvokeAfterSeconds(float seconds)
    {
        StopAllCoroutines();
        StartCoroutine(InvokeAfterSecondsCoroutine(seconds));
    }

    private IEnumerator InvokeAfterSecondsCoroutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        onDelayComplete?.Invoke();
    }
}