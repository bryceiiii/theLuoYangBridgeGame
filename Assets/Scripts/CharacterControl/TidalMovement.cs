using UnityEngine;

/// <summary>
/// 潮汐涨落平滑运动脚本
/// 模拟真实潮汐：慢起→快行→慢停，在指定Y轴区间无限循环
/// </summary>
public class TidalMovement : MonoBehaviour
{
    [Header("潮汐位置设置")]
    [Tooltip("落潮最低位置 Y")]
    public float minY = -1.83f;
    [Tooltip("涨潮最高位置 Y")]
    public float maxY = 2.27f;

    [Header("潮汐时间设置（秒）")]
    [Tooltip("从低位涨到高位的时间")]
    public float riseDuration = 8f;
    [Tooltip("从高位落到低位的时间")]
    public float fallDuration = 8f;

    [Header("运行设置")]
    [Tooltip("是否自动开始运动")]
    public bool autoStart = true;

    // 内部运动状态
    private float _currentTime;
    private bool _isRising = true; // true=涨潮 false=落潮
    private bool _isMoving = false;

    private void Start()
    {
        // 自动初始化位置为最低位
        transform.position = new Vector3(transform.position.x, minY, transform.position.z);
        if (autoStart) StartMove();
    }

    private void Update()
    {
        if (!_isMoving) return;

        if (_isRising)
        {
            // 涨潮：平滑移动到高位
            _currentTime += Time.deltaTime;
            float t = Mathf.Clamp01(_currentTime / riseDuration);
            // 正弦曲线 = 潮汐自然缓动效果
            float smoothT = Mathf.Sin(t * Mathf.PI / 2);
            SetYPosition(Mathf.Lerp(minY, maxY, smoothT));

            // 涨潮完成，切换为落潮
            if (t >= 1)
            {
                _isRising = false;
                _currentTime = 0;
            }
        }
        else
        {
            // 落潮：平滑移动到低位
            _currentTime += Time.deltaTime;
            float t = Mathf.Clamp01(_currentTime / fallDuration);
            // 正弦曲线 = 潮汐自然缓动效果
            float smoothT = Mathf.Sin(t * Mathf.PI / 2);
            SetYPosition(Mathf.Lerp(maxY, minY, smoothT));

            // 落潮完成，切换为涨潮
            if (t >= 1)
            {
                _isRising = true;
                _currentTime = 0;
            }
        }
    }

    /// <summary>
    /// 仅修改物体Y轴坐标，保持X/Z不变
    /// </summary>
    private void SetYPosition(float y)
    {
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }

    #region 外部调用方法
    /// <summary>
    /// 开始潮汐运动
    /// </summary>
    public void StartMove()
    {
        _isMoving = true;
    }

    /// <summary>
    /// 停止潮汐运动
    /// </summary>
    public void StopMove()
    {
        _isMoving = false;
    }
    #endregion
}