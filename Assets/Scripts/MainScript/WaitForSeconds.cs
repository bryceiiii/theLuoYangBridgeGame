using UnityEngine;
using System.Collections;
using System.Reflection; // 用于反射调用任意方法

/// <summary>
/// 协程等待指定秒数后执行目标脚本的指定方法
/// 可挂载在任意空物体上，支持调用任意 MonoBehaviour 脚本的无参/有参方法
/// </summary>
public class CoroutineMethodInvoker : MonoBehaviour
{
    [Header("等待执行配置")]
    [Tooltip("等待的秒数")]
    public float waitSeconds = 3f;

    [Tooltip("要调用方法的目标脚本（挂载在任意游戏物体上）")]
    public MonoBehaviour targetScript;

    [Tooltip("目标脚本中要执行的方法名（区分大小写）")]
    public string targetMethodName = "";

    [Tooltip("是否在游戏启动时自动执行（否则需手动调用StartWaitAndInvoke()）")]
    public bool autoInvokeOnStart = true;

    [Header("可选：方法参数（仅支持无参/单个参数，多个参数需扩展）")]
    public bool hasParameter = false;
    public string methodParameter = ""; // 示例：传字符串参数，其他类型需自行转换

    private void Start()
    {
        // 启动时自动执行
        if (autoInvokeOnStart)
        {
            StartWaitAndInvoke(waitSeconds);
        }
    }

    /// <summary>
    /// 手动触发：开始等待并执行目标方法（可在其他脚本中调用）
    /// 示例：FindObjectOfType<CoroutineMethodInvoker>().StartWaitAndInvoke();
    /// </summary>
    public void StartWaitAndInvoke(float time)
    {
        // 前置校验，避免报错
        if (targetScript == null)
        {
            Debug.LogError("请先赋值「targetScript」：指定要调用方法的目标脚本！");
            return;
        }
        if (string.IsNullOrEmpty(targetMethodName))
        {
            Debug.LogError("请赋值「targetMethodName」：指定要执行的方法名！");
            return;
        }

        // 启动协程
        StartCoroutine(WaitAndInvokeMethod(time));
    }

    /// <summary>
    /// 核心协程：等待指定秒数后执行目标方法
    /// </summary>
    private IEnumerator WaitAndInvokeMethod(float time)
    {
        // 等待指定秒数（协程核心：暂停执行，到时间后继续）
        Debug.Log($"开始等待 {time} 秒，之后执行 {targetScript.GetType().Name}.{targetMethodName}()");
        yield return new WaitForSeconds(time);

        // 等待结束，执行目标方法
        InvokeTargetMethod();
    }

    /// <summary>
    /// 反射调用目标方法（支持无参/简单有参）
    /// </summary>
    private void InvokeTargetMethod()
    {
        try
        {
            // 获取目标方法（BindingFlags：匹配私有/公有方法）
            MethodInfo method = targetScript.GetType().GetMethod(
                targetMethodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            );

            if (method == null)
            {
                Debug.LogError($"目标脚本 {targetScript.GetType().Name} 中未找到方法：{targetMethodName}（区分大小写！）");
                return;
            }

            // 执行方法（无参/有参分支）
            if (hasParameter && !string.IsNullOrEmpty(methodParameter))
            {
                // 示例：传字符串参数，若方法参数是int/float，需自行转换（如int.Parse(methodParameter)）
                method.Invoke(targetScript, new object[] { methodParameter });
                Debug.Log($"成功执行：{targetScript.GetType().Name}.{targetMethodName}(\"{methodParameter}\")");
            }
            else
            {
                method.Invoke(targetScript, null);
                Debug.Log($"成功执行：{targetScript.GetType().Name}.{targetMethodName}()");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"执行方法失败：{e.Message}\n请检查方法参数是否匹配！");
        }
    }

    // 停止协程（可选：需要中途取消等待时调用）
    //public void StopWaitAndInvoke()
    //{
    //    StopCoroutine(WaitAndInvokeMethod());
    //    Debug.Log("已取消等待，目标方法不会执行");
    //}
}