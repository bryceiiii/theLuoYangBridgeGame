using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 挂载到父物体上（需有Button组件）
/// 单例模式：调用侧无需公开变量，直接通过Instance调用
/// </summary>
[RequireComponent(typeof(Button))]


//获取button组件
public class ChildActivator : MonoBehaviour
{
    // 单例实例（核心：无需公开变量，直接访问）
    public static ChildActivator Instance { get; private set; }

    [Header("是否隐藏其他子物体")]
    public bool hideOtherChildren = true; // 仅这一个配置项，无多余公开变量

    private Button _parentBtn;
    private Transform _parentTrans;

    private void Awake()
    {
        // 单例初始化（确保全局唯一）
        if (Instance == null)
        {
            Instance = this;
            _parentTrans = transform;
            _parentBtn = GetComponent<Button>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 公开方法1：按索引激活子物体 + 禁用按钮（调用侧直接用）
    /// </summary>
    public void ActivateChild(int childIndex)
    {
        // 1. 禁用父物体Button
        _parentBtn.interactable = false;

        // 2. 校验索引+激活子物体
        if (childIndex < 0 || childIndex >= _parentTrans.childCount)
        {
            Debug.LogError($"子物体索引{childIndex}无效！父物体共{_parentTrans.childCount}个子物体");
            return;
        }

        // 3. 激活指定子物体（可选隐藏其他）
        for (int i = 0; i < _parentTrans.childCount; i++)
        {
            _parentTrans.GetChild(i).gameObject.SetActive(i == childIndex);
        }
    }

    /// <summary>
    /// 公开方法2：按名称激活子物体 + 禁用按钮（调用侧直接用）
    /// </summary>
    public void ActivateChild(string childName)
    {
        // 1. 禁用父物体Button
        _parentBtn.interactable = false;

        // 2. 查找+激活子物体
        Transform targetChild = _parentTrans.Find(childName);
        if (targetChild == null)
        {
            Debug.LogError($"未找到子物体：{childName}");
            return;
        }

        // 3. 激活指定子物体（可选隐藏其他）
        if (hideOtherChildren)
        {
            foreach (Transform child in _parentTrans)
            {
                child.gameObject.SetActive(child == targetChild);
            }
        }
        else
        {
            targetChild.gameObject.SetActive(true);
        }
    }

    // 可选：恢复按钮可交互（如需重置）
    public void EnableButton()
    {
        _parentBtn.interactable = true;
    }
}