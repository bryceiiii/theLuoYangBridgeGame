using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JumpScence : MonoBehaviour
{
    [Tooltip("要加载的场景名")]
    public string sceneName;

    [Header("延时加载设置")]
    [Tooltip("延迟秒数（StartCoroutine 会等待此时间再切换场景）")]
    public float delaySeconds = 1f;

    [Tooltip("是否使用异步预加载（在延时期间进行加载，延时结束后激活场景）")]
    public bool useAsyncPreload = true;

    // 直接由 UI Button 或其它代码调用：立即按配置延时跳转
    public void Jump()
    {
        StartCoroutine(JumpCoroutine(delaySeconds, useAsyncPreload));
    }

    // 可传入自定义延迟
    public void JumpDelayed(float delay)
    {
        StartCoroutine(JumpCoroutine(delay, useAsyncPreload));
    }

    private IEnumerator JumpCoroutine(float delay, bool asyncPreload)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("JumpScence: sceneName 未设置，无法跳转场景。");
            yield break;
        }

        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (!asyncPreload)
        {
            SceneManager.LoadScene(sceneName);
            yield break;
        }

        // 异步预加载：在等待之后再允许激活（可以在等待期间观察 loading progress)
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        // 当allowSceneActivation = false 时，加载会停在 0.9f，直到我们设置为 true
        op.allowSceneActivation = false;

        // 如果已经完成（很少发生），直接激活
        if (op.isDone)
        {
            yield break;
        }

        // 等待直到加载到 0.9（表示已准备好），然后激活
        while (op.progress < 0.9f)
        {
            yield return null;
        }

        // 最后激活场景
        op.allowSceneActivation = true;

        // 等待激活完成
        while (!op.isDone)
        {
            yield return null;
        }
    }
}
