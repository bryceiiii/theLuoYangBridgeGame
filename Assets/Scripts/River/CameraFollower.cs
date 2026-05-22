using System;
using UnityEngine;

/// <summary>
/// 2D平滑相机跟随
/// 任何位置变化都平滑过渡，绝不瞬移
/// 当对话者变更（非首次出现）时，会切换跟随目标并可按角色索引使用不同的 offset
/// </summary>
public class CameraFollower : MonoBehaviour
{
    [Header("基础设置")]
    [Tooltip("要跟随的目标物体（角色/锚点），可通过 ChangeFollowTarget 动态修改")]
    public Transform target;
    [Tooltip("相机相对于目标的偏移量（默认偏移，若 offsets 数组提供特定索引则会覆盖）")]
    public Vector3 offset = new Vector3(0, 0, -10);
    
    [Header("每个角色的自定义偏移（可选，顺序应与 NPCDialog.Character 对应）")]
    public Vector3[] offsets;

    [Tooltip("平滑速度（数值越大移动越快，越跟手）")]
    public float smoothSpeed = 5f;

    [Header("调试选项")]
    [Tooltip("开启后输出调试日志")]
    public bool debugMode = false;

    // 平滑阻尼专用变量（无需修改）
    private Vector3 _velocity = Vector3.zero;

    private void OnEnable()
    {
        // 订阅 UIManager 的对话名变更事件（oldName, newName）
        UIManager.OnDialogNameChanged += HandleDialogNameChanged;
        if (debugMode) Debug.Log("[CameraFollower] 已订阅 OnDialogNameChanged");
    }

    private void OnDisable()
    {
        UIManager.OnDialogNameChanged -= HandleDialogNameChanged;
        if (debugMode) Debug.Log("[CameraFollower] 已取消订阅 OnDialogNameChanged");
    }

    // 固定更新，避免相机抖动
    void FixedUpdate()
    {
        if (target == null)
        {
            if (debugMode) Debug.Log("[CameraFollower] 未设置 target，跳过跟随更新");
            return;
        }

        // 计算目标位置：目标坐标 + 偏移量
        Vector3 targetPos = target.position + offset;
        // 只修改X/Y轴，Z轴保持相机深度（2D核心）
        targetPos.z = offset.z;

        // 计算 smoothTime（避免除以0）
        float smoothTime = (smoothSpeed > 0f) ? 1f / smoothSpeed : 0.0001f;
        if (debugMode) Debug.Log($"[CameraFollower] SmoothTime={smoothTime:F4} 目标={target.name} 目标位置={targetPos}");

        // 平滑移动（SmoothDamp）
        transform.position = Vector3.SmoothDamp(
            current: transform.position,
            target: targetPos,
            ref _velocity,
            smoothTime
        );
    }
    //1,跟随的物体信息在NPCDialog.Character数组里，UIManager会通过事件通知CameraFollower切换跟随目标
    //2,Character数组的顺序应与对话者名字在UIManager.OnDialogNameChanged事件中传入的名字对应，CameraFollower会根据索引选择对应的offset
    /// <summary>
    /// 外部调用：动态更换跟随目标（自动平滑移动过去）,CharacterIndex下标为-1 表示使用默认 offset 或提供的 vector 参数
    /// </summary>
    public void ChangeFollowTarget(Transform newTarget, int characterIndex = -1,Vector3? vector=default)
    {
        if (newTarget == null)
        {
            if (debugMode) Debug.LogWarning("[CameraFollower] ChangeFollowTarget: newTarget 为 null，忽略");
            return;
        }

        target = newTarget;
        

        // 如果提供了 offsets 且索引有效，则覆盖当前 offset
        if (offsets != null && characterIndex >= 0 && characterIndex < offsets.Length)
        {
            offset = offsets[characterIndex];
            if (debugMode) Debug.Log($"[CameraFollower] 切换跟随目标到 {newTarget.name}（索引 {characterIndex}），应用 offsets[{characterIndex}] = {offset}");
        }
        else
        {
            offset = vector ?? offset; // 恢复默认 offset
            if (debugMode) Debug.Log($"[CameraFollower] 切换跟随目标到 {newTarget.name}（索引 {characterIndex}），使用默认 offset = {offset}");
        }
    }

    /// <summary>
    /// UIManager 通知后处理方法：
    /// 只有在 oldName 非空且与 newName 不同时才被视为“切换”
    /// 通过 GameManager.Instance.npc.Character 匹配角色 GameObject.name 来查找 Transform
    /// </summary>
    private void HandleDialogNameChanged(string oldName, string newName)
    {
        //if (string.IsNullOrEmpty(oldName))
        //{
        //    if (debugMode) Debug.Log("[CameraFollower] HandleDialogNameChanged: oldName 为空（首次出现），不视为切换");
        //    return; // 第一次出现不算更换
        //}
        if (oldName == newName)
        {
            if (debugMode) Debug.Log("[CameraFollower] HandleDialogNameChanged: 名字未变更，忽略");
            return;
        }

        if (debugMode) Debug.Log($"[CameraFollower] 对话者更换：{oldName} -> {newName}，尝试查找对应角色");

        var npc = GameManager.Instance?.npc;
        if (npc == null || npc.Character == null)
        {
            if (debugMode) Debug.LogWarning("[CameraFollower] 无法获取 GameManager.Instance.npc 或 npc.Character");
            return;
        }

        var chars = npc.Character;
        for (int i = 0; i < chars.Length; i++)
        {
            var go = chars[i];
            if (go == null) continue;
            // 通过 GameObject.tag 匹配对话的 name 字段（若有自定义映射，请改用更可靠的方法）
            if (go.name == newName)
            {
                if (debugMode) Debug.Log($"[CameraFollower] 找到匹配角色 {go.name}（索引 {i}），调用 ChangeFollowTarget");
                ChangeFollowTarget(go.transform, i);
                return;
            }
        }

        if (debugMode) Debug.LogWarning($"[CameraFollower] 未在 NPCDialog.Character 中找到名称为 '{newName}' 的角色，请检查名称映射或使用更稳健的匹配策略");
    }

    /// <summary>
    /// 外部调用：直接设置目标位置（依然平滑移动）
    /// </summary>
    public void SetCameraTargetPos(Vector3 targetPos)
    {
        GameObject tempTarget = new GameObject("TempCameraTarget");
        tempTarget.transform.position = targetPos;
        target = tempTarget.transform;
        Destroy(tempTarget, 2f);
        if (debugMode) Debug.Log($"[CameraFollower] SetCameraTargetPos 设置临时目标位置 {targetPos}");
    }
    
}