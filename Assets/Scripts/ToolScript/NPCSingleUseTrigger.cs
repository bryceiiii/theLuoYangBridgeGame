using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NPCSingleUseTrigger : MonoBehaviour
{
    [Tooltip("触发后是否禁用整个 GameObject（否则仅禁用 Collider2D）")]
    public bool disableAfterUse = false;

    // 标记是否已被触发
    [HideInInspector]
    public bool used = false;

    /// <summary>
    /// 标记为已触发并根据配置禁用物体或碰撞器
    /// </summary>
    public void MarkUsed()
    {
        used = true;
        if (disableAfterUse)
        {
            gameObject.SetActive(false);
        }
        else
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }
}