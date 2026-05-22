using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ToggleObject : MonoBehaviour
{
    [Header("要控制的物体")]
    public GameObject targetObj;

    void Start()
    {
        // 绑定按钮点击事件
        GetComponent<Button>().onClick.AddListener(ToggleActive);
    }

    // 切换显示/隐藏
    void ToggleActive()
    {
        if (targetObj == null) return;
        // 取反当前状态：显示→隐藏，隐藏→显示
        targetObj.SetActive(!targetObj.activeSelf);
    }
}