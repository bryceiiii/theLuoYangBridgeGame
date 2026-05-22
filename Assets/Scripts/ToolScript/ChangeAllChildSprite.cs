using UnityEngine;

/// <summary>
/// 批量替换父物体下【所有子物体+自身】的 SpriteRenderer 图片
/// 提供公共方法，支持外部脚本/按钮调用
/// </summary>
public class ChangeAllChildSprite : MonoBehaviour
{
    public Sprite targetSprite;
    /// <summary>
    /// 【外部调用核心方法】替换所有子物体的Sprite
    /// </summary>
    /// <param name="targetSprite">目标图片</param>
    public void UpdateAllChildSprite(Sprite targetSprite)
    {
        // 空值判断：防止传入空图片报错
        if (targetSprite == null)
        {
            Debug.LogWarning("目标Sprite为空！", this);
            return;
        }

        // 获取【自身+所有子物体】的SpriteRenderer（包含隐藏物体）
        SpriteRenderer[] allRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        // 遍历所有组件，统一替换图片
        foreach (SpriteRenderer renderer in allRenderers)
        {
            renderer.sprite = targetSprite;
        }

        Debug.Log($"✅ 成功替换 {allRenderers.Length} 个物体的Sprite！", this);
    }

    /// <summary>
    /// 清空所有子物体的Sprite（可选功能）
    /// </summary>
    public void ClearAllChildSprite()
    {
        SpriteRenderer[] allRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer renderer in allRenderers)
        {
            renderer.sprite = null;
        }
        Debug.Log("✅ 已清空所有子物体的Sprite！", this);
    }
}