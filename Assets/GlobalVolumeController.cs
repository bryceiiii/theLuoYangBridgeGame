using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 全局音量控制：统一管理所有场景的 AudioSource
/// 适配每个场景 Canvas 自带 AudioSource 的结构
/// </summary>
public class GlobalVolumeController : MonoBehaviour
{
    public static GlobalVolumeController Instance;

    [Header("音量滑块")]
    public Slider volumeSlider;

    // 音量保存 Key
    private const string VOLUME_KEY = "GlobalVolume";
    private float _globalVolume = 1f;

    void Awake()
    {
        // 单例 + 跨场景不销毁
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 读取上次保存的音量
        _globalVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);

        // 监听场景加载：新场景进来自动给所有 AudioSource 设音量
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // 绑定滑块事件
        if (volumeSlider != null)
        {
            volumeSlider.value = _globalVolume;
            volumeSlider.onValueChanged.AddListener(OnVolumeChange);
        }

        // 初始应用音量
        ApplyVolumeToAllAudioSource();
    }

    /// <summary>
    /// 滑块拖动时更新音量
    /// </summary>
    void OnVolumeChange(float value)
    {
        _globalVolume = value;
        ApplyVolumeToAllAudioSource();
        // 保存音量
        PlayerPrefs.SetFloat(VOLUME_KEY, value);
    }

    /// <summary>
    /// 场景加载完成：自动给新场景的 AudioSource 设音量
    /// </summary>
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyVolumeToAllAudioSource();
    }

    /// <summary>
    /// 给场景里【所有 AudioSource】统一设置音量
    /// </summary>
    public void ApplyVolumeToAllAudioSource()
    {
        AudioSource[] allAudio = Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var audio in allAudio)
        {
            // 只控制名字带 BGM 的 AudioSource
            if (audio.gameObject.name.Contains("BGM"))
            {
                audio.volume = _globalVolume;
            }
        }
    }
}