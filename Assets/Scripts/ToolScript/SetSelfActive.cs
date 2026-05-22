using UnityEngine;

public class SetSelfActive : MonoBehaviour
{
    public string GameObjectName;
    private GameObject child;
    public float delayTime = 4f;
    public float deactiveDelayTime = 6.5f;
    public bool isDeactive = true;
    public void Start()
    {
        // 用 ?. 自动处理空引用，一步获取子物体
        GameObject child = this?.transform?.GetChild(0)?.gameObject;

        if (child != null)
        {
            Debug.Log($"成功获取子物体：{child.name}");
        }
        else
        {
            Debug.LogError("获取子物体失败，请检查物体名或子物体数量！");
        }
        SetActiveAndDeActive(child);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetActiveAndDeActive(GameObject child)
    {
        ActiveController.Instance.ActivateWithDelay(child, delayTime);
        if (isDeactive)
            ActiveController.Instance.DeactivateWithDelay(child, deactiveDelayTime);
    }
}
