using UnityEngine;
using System.Collections;

/// <summary>
/// 木头旋转控制器 + 游戏流程控制（碰撞→对话→旋转）
/// 挂载在任意物体上（建议挂载到woodParent父物体）
/// </summary>
public class WoodRotationController : MonoBehaviour
{
    [Header("旋转配置")]
    public GameObject woodParent; // 需旋转的父物体（拖拽赋值）
    public float targetRotation = 60f; // 目标旋转角度上限（Z轴，绝对值，最大不超过60）
    public float rotationDuration = 2f; // 旋转耗时（秒）
    public AudioSource audioSource; // 可选：旋转完成后播放的音效组件（拖拽赋值）
    [Header("流程状态标记")]
    private bool hasRotated = false; // 是否已旋转（避免重复执行）
    /*private bool isDialogTriggeredByCollision = false;*/ // 碰撞是否已触发对话
    public GameObject Tide; // 潮水对象（拖拽赋值）
    void Update()
    {
        // 空值保护：先检查GameManager单例是否存在
        if (GameManager.Instance == null)
        {
            Debug.LogError("WoodRotationController：GameManager实例不存在！");
            return;
        }

        // 检查对话组件是否赋值
        if (GameManager.Instance.npc == null)
        {
            Debug.LogWarning("WoodRotationController：GameManager中的NPCDialog未赋值！");
            return;
        }

        //碰撞次数到17 → 触发对话（仅一次）
        ProcessCollisionTriggerDialog();
    }

    /// <summary>
    /// 流程1：碰撞次数达17触发对话
    /// </summary>
    /// 
    private IEnumerator RotateAndDialogWait(float time)
    {
        ProcessDialogEndTriggerRotation();
        yield return new WaitForSeconds(time);
        GameManager.Instance.npc.DisplayDialog();
    }
    private void ProcessCollisionTriggerDialog()
    {
        if (GameManager.Instance.collisionTotalCount == 17 && !hasRotated)
        {
            hasRotated = true;
            StartCoroutine(RotateAndDialogWait(3f));

            Debug.Log("WoodRotationController：碰撞次数达17，触发对话");
        }
    }

    /// <summary>
    /// 流程2：对话结束（索引10）启动旋转
    /// </summary>
    private void ProcessDialogEndTriggerRotation()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
        Tide.SetActive(true);
        StartWoodRotation();

        Debug.Log("WoodRotationController：对话结束，启动木头旋转");
    }

    /// <summary>
    /// 启动旋转协程（内部调用）
    /// </summary>
    private void StartWoodRotation()
    {
        hasRotated = true;
        StartCoroutine(RotateAllChildrenCoroutine());
    }

    /// <summary>
    /// 核心协程：平滑旋转woodParent下所有子物体
    /// 每个子物体随机选择顺/逆时针，角度在 targetRotation 与 60 度上限之间（取较小值）
    /// </summary>
    private IEnumerator RotateAllChildrenCoroutine()
    {
        // 空值保护
        if (woodParent == null)
        {
            Debug.LogError("WoodRotationController：未指定woodParent！请在Inspector赋值");
            hasRotated = false; // 复位标记，避免流程卡死
            yield break;
        }

        float elapsedTime = 0f;
        int childCount = woodParent.transform.childCount;

        // 记录所有子物体初始旋转角度
        Quaternion[] startRotations = new Quaternion[childCount];
        for (int i = 0; i < childCount; i++)
        {
            startRotations[i] = woodParent.transform.GetChild(i).rotation;
        }

        // 为每个子物体生成随机角度（符号随机：顺时针为负，逆时针为正）
        float maxAngle = Mathf.Min(Mathf.Abs(targetRotation), 60f);
        float[] childTargetAngles = new float[childCount];
        for (int i = 0; i < childCount; i++)
        {
            float angle = Random.Range(0f, maxAngle);
            if (Random.value < 0.5f) angle = -angle; // 50% 概率取负（顺时针）
            childTargetAngles[i] = angle;
        }

        // 平滑插值旋转
        while (elapsedTime < rotationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / rotationDuration);

            for (int i = 0; i < childCount; i++)
            {
                Transform child = woodParent.transform.GetChild(i);
                Quaternion targetRot = startRotations[i] * Quaternion.Euler(0, 0, childTargetAngles[i]);
                child.rotation = Quaternion.Lerp(startRotations[i], targetRot, t);
            }

            yield return null;
        }

        // 强制修正最终角度（避免插值精度问题）
        for (int i = 0; i < childCount; i++)
        {
            Transform child = woodParent.transform.GetChild(i);
            Quaternion targetRot = startRotations[i] * Quaternion.Euler(0, 0, childTargetAngles[i]);
            child.rotation = targetRot;
        }

        Debug.Log("WoodRotationController：木头子物体旋转完成！");

        // 旋转完成后触发新对话（如需）
        //if (GameManager.Instance.npc != null)
        //{
        //    GameManager.Instance.dialogInfoIndex = 10;
        //    GameManager.Instance.npc.DisplayDialog();
        //}
    }

    /// <summary>
    /// 可选：复位所有状态（用于重复触发流程）
    /// </summary>
    public void ResetAllStates()
    {
        hasRotated = false;

        GameManager.Instance.collisionTotalCount = 0;
        GameManager.Instance.dialogInfoIndex = 0;
        Debug.Log("WoodRotationController：所有流程+旋转状态已复位");
    }
}