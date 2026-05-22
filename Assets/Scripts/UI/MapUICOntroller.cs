using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

// ====================== 配置表结构 ======================
//[System.Serializable]
//public class LandmarkConfig
//{
//    public string landmarkName;
//    public string nextSceneName;
//    public bool goToNextScene = true;
//    public bool useHoverHighlight = true;
//    public Color highlightColor = new Color(1.2f, 1.2f, 1.2f, 1f);
//}

//[CreateAssetMenu(fileName = "MapLandmarkConfig", menuName = "游戏/地图地标配置")]
//public class SceneLoaderConfig : ScriptableObject
//{
//    public List<LandmarkConfig> allLandmarks;
//    public LandmarkConfig GetConfig(String name) => allLandmarks.Find(x => x.landmarkName == name);
//}
//// ========================================================

public class MapUICOntroller : MonoBehaviour
{
    public static MapUICOntroller Instance { get; private set; }
    public SceneLoader[] sceneLoaders;
    public GameObject lockersParent;
    public GameObject exclamationParent;

    [Header("进入地图次数（控制GuiderUI显示）")]
    public int enterMapCount;

    [Header("GuiderUI 延迟设置")]
    public float showDelay = 1.5f;
    public float showDuration = 3f;

    [Header("地图地标配置")]
    public SceneLoaderConfig landmarkConfig;

    [Header("调试")]
    public bool debugMode = true;

    private GameObject[] exclamationChildren;
    private GameObject[] lockerChildren;
    public static int currentActiveIndex = 0;
    private GameObject _sceneLoaderParent;
    private readonly string _loaderParentName = "SceneLoaderParent";

    // GuiderUI 相关
    private GameObject guiderUIParent;
    private GameObject[] guiderUIChildren;
    private Coroutine guiderCoroutine;

    // ====================== 初始配置缓存（仅存储索引与地标）======================
    private int _originalActiveIndex;                     // 原始激活索引
    private List<LandmarkConfig> _originalLandmarkConfigs;// 原始地标配置备份
    // ============================================================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // 自动存储初始配置
            SaveOriginalConfig();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        InitChildrenArrays();
        ApplyInheritedState();
        StartGuiderUIAnimation();
    }

    // ====================== 存储初始配置 ======================
    [ContextMenu("存储初始配置")]
    public void SaveOriginalConfig()
    {
        // 只存激活索引
        _originalActiveIndex = currentActiveIndex;

        // 备份地标配置
        if (landmarkConfig != null && landmarkConfig.allLandmarks != null)
        {
            _originalLandmarkConfigs = new List<LandmarkConfig>();
            foreach (var config in landmarkConfig.allLandmarks)
            {
                LandmarkConfig original = new LandmarkConfig();
                original.landmarkName = config.landmarkName;
                original.nextSceneName = config.nextSceneName;
                original.goToNextScene = config.goToNextScene;
                original.useHoverHighlight = config.useHoverHighlight;
                original.highlightColor = config.highlightColor;
                _originalLandmarkConfigs.Add(original);
            }
        }

        if (debugMode)
            Debug.Log($"✅ 已存储初始配置\n激活索引：{_originalActiveIndex}\n地标配置已备份");
    }

    // ====================== 恢复初始配置 ======================
    [ContextMenu("恢复初始配置")]
    public void RestoreOriginalConfig()
    {
        if (_originalLandmarkConfigs == null)
        {
            Debug.LogError("未存储初始配置！");
            return;
        }

        // 只恢复激活索引
        currentActiveIndex = _originalActiveIndex;

        // 恢复地标配置
        if (landmarkConfig != null)
        {
            landmarkConfig.allLandmarks.Clear();
            landmarkConfig.allLandmarks.AddRange(_originalLandmarkConfigs);
        }

        // 刷新场景状态
        InitChildrenArrays();
        ApplyInheritedState();
        StartGuiderUIAnimation();

        if (debugMode)
            Debug.Log("🔄 已恢复初始配置");
    }
    // ==========================================================

    private void InitChildrenArrays()
    {
        if (lockersParent == null) lockersParent = GameObject.Find("Lockers");
        if (exclamationParent == null) exclamationParent = GameObject.Find("！");

        if (exclamationParent == null || lockersParent == null)
        {
            Debug.LogError("[UIManager] 未找到Lockers/！父物体");
            return;
        }

        exclamationChildren = new GameObject[5];
        lockerChildren = new GameObject[5];

        foreach (Transform child in exclamationParent.transform)
        {
            if (int.TryParse(child.name.Replace("！", ""), out int index) && index >= 1 && index <= 5)
            {
                exclamationChildren[index - 1] = child.gameObject;
                AddActiveListener(child.gameObject, index - 1);
            }
        }

        foreach (Transform child in lockersParent.transform)
        {
            if (int.TryParse(child.name.Replace("Locker", ""), out int index) && index >= 1 && index <= 5)
            {
                lockerChildren[index - 1] = child.gameObject;
            }
        }

        InitGuiderUI();
    }

    private void InitGuiderUI()
    {
        guiderUIParent = GameObject.Find("GuiderUI");
        if (guiderUIParent == null)
        {
            if (debugMode) Debug.LogWarning("[UIManager] 未找到场景中的 GuiderUI 物体！");
            return;
        }

        int childCount = guiderUIParent.transform.childCount;
        guiderUIChildren = new GameObject[childCount];
        for (int i = 0; i < childCount; i++)
        {
            guiderUIChildren[i] = guiderUIParent.transform.GetChild(i).gameObject;
            guiderUIChildren[i].SetActive(false);
        }
    }

    private void StartGuiderUIAnimation()
    {
        if (guiderUIChildren == null || guiderUIChildren.Length == 0) return;
        if (enterMapCount < 0 || enterMapCount >= guiderUIChildren.Length) return;

        if (guiderCoroutine != null) StopCoroutine(guiderCoroutine);
        guiderCoroutine = StartCoroutine(GuiderUIDelayCoroutine());
    }

    private IEnumerator GuiderUIDelayCoroutine()
    {
        foreach (var child in guiderUIChildren) child.SetActive(false);
        yield return new WaitForSeconds(showDelay);

        GameObject targetUI = guiderUIChildren[enterMapCount];
        if (targetUI != null) targetUI.SetActive(true);

        yield return new WaitForSeconds(showDuration);
        if (targetUI != null) targetUI.SetActive(false);
    }

    // =================================改动内容：添加检测未激活图标点击的反馈=================================
    public void ClickWrongIcon()
    {
        if (guiderUIChildren == null || guiderUIChildren.Length < 8)
        {
            if (debugMode) Debug.LogWarning("GuiderUI子物体数量不足，无法显示第8个索引的提示");
            return;
        }

        if (guiderCoroutine != null) StopCoroutine(guiderCoroutine);
        guiderCoroutine = StartCoroutine(ShowWrongIconGuiderCoroutine());
    }

    private IEnumerator ShowWrongIconGuiderCoroutine()
    {
        // 隐藏所有其它UI
        foreach (var child in guiderUIChildren) child.SetActive(false);

        // 获取第八个索引（下标为7）
        GameObject targetUI = guiderUIChildren[7];
        if (targetUI != null) targetUI.SetActive(true);

        yield return new WaitForSeconds(showDuration);

        if (targetUI != null) targetUI.SetActive(false);
    }
    // ======================================================================================================

    private void AddActiveListener(GameObject targetObj, int index)
    {
        ActiveChangeListener listener = targetObj.GetComponent<ActiveChangeListener>();
        if (listener == null) listener = targetObj.AddComponent<ActiveChangeListener>();
        listener.onActiveChanged += (isActive) => { if (isActive) UpdateGlobalState(index); };
    }

    private void UpdateGlobalState(int index)
    {
        if (index < 0 || index >= 5) return;
        currentActiveIndex = index;

        for (int i = 0; i < 5; i++)
        {
            if (exclamationChildren[i] != null) exclamationChildren[i].SetActive(i == index);
            if (lockerChildren[i] != null) lockerChildren[i].SetActive(i != index);
        }

        UpdateSceneLoadersClickState(index);
    }

    private void UpdateSceneLoadersClickState(int targetIndex)
    {
        _sceneLoaderParent = GameObject.Find(_loaderParentName);
        if (_sceneLoaderParent == null) return;

        int childCount = _sceneLoaderParent.transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = _sceneLoaderParent.transform.GetChild(i);
            SceneLoader loader = child.GetComponent<SceneLoader>();
            if (loader == null) continue;

            loader.useClick = (i == targetIndex);

            if (landmarkConfig != null)
            {
                LandmarkConfig config = landmarkConfig.GetConfig(child.name);
                if (config != null)
                {
                    loader.goToNextScene = config.goToNextScene;
                    loader.nextSceneName = config.nextSceneName;
                    loader.useHoverHighlight = config.useHoverHighlight;
                    loader.highlightColor = config.highlightColor;
                }
            }
        }
    }

    private void ApplyInheritedState()
    {
        if (exclamationChildren == null || lockerChildren == null) return;

        for (int i = 0; i < 5; i++)
        {
            if (exclamationChildren[i] != null) exclamationChildren[i].SetActive(i == currentActiveIndex);
            if (lockerChildren[i] != null) lockerChildren[i].SetActive(i != currentActiveIndex);
        }

        UpdateSceneLoadersClickState(currentActiveIndex);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitChildrenArrays();
        ApplyInheritedState();
        StartGuiderUIAnimation();
    }

    public void SwitchActiveExclamation(int index) => UpdateGlobalState(index);
    public void RefreshGuiderUI() => StartGuiderUIAnimation();

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;
}

// 辅助脚本
public class ActiveChangeListener : MonoBehaviour
{
    public System.Action<bool> onActiveChanged;
    private bool _lastActiveState;

    private void Awake() => _lastActiveState = gameObject.activeSelf;
    private void Update()
    {
        if (gameObject.activeSelf != _lastActiveState)
        {
            _lastActiveState = gameObject.activeSelf;
            onActiveChanged?.Invoke(_lastActiveState);
        }
    }
}