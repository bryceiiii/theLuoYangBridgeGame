using System.Collections;
using UnityEngine;
using UnityEngine.UI; // 引入UI命名空间（原生Text必备）

public class TextTypeWriter : MonoBehaviour
{
    // 拖入场景中的原生Text组件（替换TMP）
    public Text dialogText;
    // 打字间隔（可在Inspector调整，默认0.15秒/字）
    public float typeInterval = 0.15f;

    /// <summary>
    /// 核心逐字打印协程（仅适配原生Text）
    /// </summary>
    /// <param name="targetText">要赋值的Text组件</param>
    /// <param name="fullContent">完整对话文本</param>
    IEnumerator TypeByChar(Text targetText, string fullContent)
    {
        // 空引用防护：避免Text组件未赋值导致报错
        if (targetText == null)
        {
            Debug.LogError("原生Text组件未赋值！", this);
            yield break;
        }

        // 清空原有文本，避免叠加
        targetText.text = "";

        // 逐字截取并赋值
        for (int i = 0; i < fullContent.Length; i++)
        {
            // 截取前i+1个字符（从0开始，i=0时取第一个字）
            targetText.text = fullContent.Substring(0, i + 1);
            // 等待指定间隔
            yield return new WaitForSeconds(typeInterval);
        }
    }

    /// <summary>
    /// 外部调用：启动逐字打印（适配你的对话触发逻辑）
    /// </summary>
    /// <param name="content">要显示的对话内容</param>
    public void StartTypeWriter(string content)
    {
        // 停止之前的打字协程，避免多次触发文字叠加
        StopAllCoroutines();
        // 启动新的逐字打印
        StartCoroutine(TypeByChar(dialogText, content));
    }

    /// <summary>
    /// 快速跳过打字：直接显示完整文本（可选，比如按空格加速）
    /// </summary>
    public void SkipTypeWriter(string fullContent)
    {
        StopAllCoroutines();
        if (dialogText != null)
        {
            dialogText.text = fullContent;
        }
    }
}