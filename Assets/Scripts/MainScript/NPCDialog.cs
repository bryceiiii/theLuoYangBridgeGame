using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using QuizSystem;


public class NPCDialog : MonoBehaviour
{
    public GameObject[] Character;//游戏角色
    // 【核心修复】Unity 仅支持这种纯可序列化结构
    [System.Serializable]
    public class DialogGroup
    {
        public List<DialogInfo> infos; // 用List代替数组，面板可编辑
    }

    // 现在这个列表在面板里 100% 可以编辑！
    public List<DialogGroup> dialogInfoList;

    public int contentIndex;
    public int num = 0;

    // 持有延时协程引用，便于外部取消（如果存在多个并发需求可改为 List<Coroutine>）
    private Coroutine _delayedDisplayCoroutine;
    public Vector3 ZoomOffset = new Vector3(0, 12f, -10f);
    public Vector3 NormalOffset = new Vector3(0, 4.2f, -10f);

    void Start()
    {
        contentIndex = 0;
    }

    /// <summary>
    /// 外部调用：延迟触发 DisplayDialog。
    /// 返回正在运行的 Coroutine 引用（delay<=0 时立即执行并返回 null）。
    /// 可通过 CancelDelayedDisplay 取消该协程。
    /// </summary>
    public Coroutine InvokeDisplayDialogDelayed(float delaySeconds)
    {
        // 立即触发的快速路径
        if (delaySeconds <= 0f)
        {
            DisplayDialog();
            return null;
        }

        // 如果已有正在运行的延时协程，先取消（按需可改为允许并发）
        if (_delayedDisplayCoroutine != null)
        {
            StopCoroutine(_delayedDisplayCoroutine);
            _delayedDisplayCoroutine = null;
        }

        _delayedDisplayCoroutine = StartCoroutine(InvokeDisplayDialogCoroutine(delaySeconds));
        return _delayedDisplayCoroutine;
    }

    
    private IEnumerator InvokeDisplayDialogCoroutine(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);

        // 协程结束前可能已被取消或对象销毁，做二次校验
        _delayedDisplayCoroutine = null;
        if (this == null || gameObject == null) yield break;

        DisplayDialog();
    }

    public void DisplayDialog()
    {
        if (GameManager.Instance.dialogInfoIndex > 100) return;

        // 安全获取当前对话组
        if (GameManager.Instance.dialogInfoIndex >= dialogInfoList.Count) return;
        var currentGroup = dialogInfoList[GameManager.Instance.dialogInfoIndex].infos;

        // 自动跳过空对话组
        if (currentGroup == null || currentGroup.Count == 0)
        {
            Debug.LogWarning($"跳过空对话组：{GameManager.Instance.dialogInfoIndex}");
            GameManager.Instance.dialogInfoIndex++;
            contentIndex = 0;
            DisplayDialog();
            return;
        }

        // 对话组结束逻辑
        if (contentIndex >= currentGroup.Count)
        {
            if (GameManager.Instance.dialogInfoIndex == 100) { }
            else if (GameManager.Instance.dialogInfoIndex == 1 && contentIndex >= currentGroup.Count)
            {
                GameManager.Instance.RiverDialogEnd.Play();
                GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(Character[0].transform, -1, ZoomOffset);//索引无效，可以用参数
                GameManager.Instance.dialogInfoIndex++;
            }
            else if (GameManager.Instance.dialogInfoIndex == 2 && contentIndex >= currentGroup.Count)
            {
                ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[0], 2.5f);
                ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[1], 1f);
                ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[2], 1f);
                var img = UIManager.Instance.GuiderUI[3].GetComponent<UnityEngine.UI.Image>();
                if (img != null)
                {
                    ActiveController.Instance.StartPulse(img);
                }
                ChildActivator.Instance.EnableButton();
                GameManager.Instance.RiverDialogEnd.Play();
                GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(Character[0].transform, -1, ZoomOffset);
            }
            else if (GameManager.Instance.dialogInfoIndex == 4 && contentIndex >= currentGroup.Count)
            {
                GameManager.Instance.RiverDialogEnd.Play();
                GameObject.FindAnyObjectByType<CameraFollower>().ChangeFollowTarget(Character[2].transform, -1, ZoomOffset);
                ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[0], 1f);
                ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[0], 3f);
            }
            else if (GameManager.Instance.dialogInfoIndex == 6 && contentIndex >= currentGroup.Count)
                SceneManager.LoadScene("Dialog");
            else if (GameManager.Instance.dialogInfoIndex == 8 && contentIndex >= currentGroup.Count)
            {
                MapUICOntroller.Instance.enterMapCount++;
                MapUICOntroller.currentActiveIndex = 3;
                SceneManager.LoadScene("Map");
            }
            else if (GameManager.Instance.dialogInfoIndex == 9 && contentIndex >= currentGroup.Count)
            {
                MapUICOntroller.Instance.enterMapCount++;
                MapUICOntroller.currentActiveIndex = 1;
                SceneManager.LoadScene("Map");
            }
            else if (GameManager.Instance.dialogInfoIndex == 11 && contentIndex >= currentGroup.Count)
                SceneManager.LoadScene("BuildStoneGame");
            else if (GameManager.Instance.dialogInfoIndex == 13 && contentIndex >= currentGroup.Count)
            {
                ActiveController.Instance.ActivateWithDelay(GameObject.Find("GuiderDialog").transform.GetChild(0).gameObject, 1f);
                ActiveController.Instance.DeactivateWithDelay(GameObject.Find("GuiderDialog").transform.GetChild(0).gameObject, 5.5f);
                GameObject exclamationParent2 = GameObject.Find("!");
                if (exclamationParent2 != null)
                {
                    Transform targetChild = exclamationParent2.transform.GetChild(0);
                    if (targetChild != null) targetChild.gameObject.SetActive(true);
                }
                GameManager.Instance.dialogInfoIndex++;
            }
            else if (GameManager.Instance.dialogInfoIndex == 12 && contentIndex >= currentGroup.Count)
            {
                GameStateManager.Instance.ResetGame();//重置Build类的游戏
                MapUICOntroller.currentActiveIndex = 4;
                MapUICOntroller.Instance.enterMapCount++;
                SceneManager.LoadScene("Map");
            }
            else if (GameManager.Instance.dialogInfoIndex == 14 && contentIndex >= currentGroup.Count)
                SceneManager.LoadScene("PickUpOysters");
            else if (GameManager.Instance.dialogInfoIndex == 16 && contentIndex >= currentGroup.Count)
            {
                MapUICOntroller.currentActiveIndex = 2;
                MapUICOntroller.Instance.enterMapCount++;
                SceneManager.LoadScene("Map");
            }
            else if (GameManager.Instance.dialogInfoIndex == 18 && contentIndex >= currentGroup.Count)
            {
                GameObject.Find("Tides").SetActive(false);
                GameManager.Instance.dialogInfoIndex++;
                FindAnyObjectByType<CoroutineMethodInvoker>().StartWaitAndInvoke(2f);
            }
            else if (GameManager.Instance.dialogInfoIndex == 19 && contentIndex >= currentGroup.Count)
            {
                GameObject.FindWithTag("MainCamera").GetComponent<PlayableDirector>().Play();
                FindAnyObjectByType<CoroutineMethodInvoker>().StartWaitAndInvoke(4.5f);
                GameManager.Instance.dialogInfoIndex++;
            }
            else if (GameManager.Instance.dialogInfoIndex == 20 && contentIndex >= currentGroup.Count)
                SceneManager.LoadScene("PlaceOyster");
            else if (GameManager.Instance.dialogInfoIndex == 21 && contentIndex >= currentGroup.Count)
            {
                MapUICOntroller.currentActiveIndex = 1;
                MapUICOntroller.Instance.enterMapCount++;
                ChangeLandmarkScene("BuildHouse", "BuildHouse2");
                SceneManager.LoadScene("Map");


            }
            else if (GameManager.Instance.dialogInfoIndex == 22 && contentIndex >= currentGroup.Count)
            {
                //MapUICOntroller.Instance.RestoreOriginalConfig();恢复配置
                MapUICOntroller.currentActiveIndex = 3;
                MapUICOntroller.Instance.enterMapCount++;
                ChangeLandmarkScene("River", "MoveFloatBridge");
                SceneManager.LoadScene("Map");


            }
            else if (GameManager.Instance.dialogInfoIndex == 23 && contentIndex >= currentGroup.Count)
            {
                ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[1], 0f);//transition过渡动画播放
                ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[0], 2.2f);
                ActiveController.Instance.FadeOutAndDeactivate(UIManager.Instance.GuiderUI[0], 6.4f);
                StartCoroutine(InvokeDisplayDialogCoroutine(8.5f));
                ChangeAllChildSprite[] allSpriteChangers = Object.FindObjectsByType<ChangeAllChildSprite>(FindObjectsSortMode.None);
                allSpriteChangers[0].UpdateAllChildSprite(allSpriteChangers[0].targetSprite);
                allSpriteChangers[1].UpdateAllChildSprite(allSpriteChangers[1].targetSprite);
                GameManager.Instance.dialogInfoIndex++;

            }
            else if (GameManager.Instance.dialogInfoIndex == 24 && contentIndex >= currentGroup.Count)
            {
                ActiveController.Instance.FadeInAndActivate(UIManager.Instance.GuiderUI[2], 1, 2f);
                UIManager.Instance.GuiderUI[3].SetActive(false);
                InvokeDisplayDialogDelayed(5f);
                GameManager.Instance.dialogInfoIndex++;


            }
            else if (GameManager.Instance.dialogInfoIndex == 25 && contentIndex >= currentGroup.Count)
            {
                ActiveController.Instance.FadeInAndActivate(UIManager.Instance.GuiderUI[4], 1, 2f);
                StartCoroutine(InvokeDisplayDialogCoroutine(3f));
                GameManager.Instance.dialogInfoIndex++;
            }
            else if (GameManager.Instance.dialogInfoIndex == 26 && contentIndex >= currentGroup.Count)
            {
                UIManager.Instance.GuiderUI[3].SetActive(true);
                ActiveController.Instance.FadeInAndActivate(UIManager.Instance.GuiderUI[5], 0, 1f);
                ActiveController.Instance.FadeInAndActivate(UIManager.Instance.GuiderUI[6], 3, 1.5f);//第9秒蔡襄祠
                ActiveController.Instance.FadeInAndActivate(UIManager.Instance.GuiderUI[7], 6, 1.5f);
                GameManager.Instance.dialogInfoIndex++;
                StartCoroutine(InvokeDisplayDialogCoroutine(10.5f));
                
            }
            else if (GameManager.Instance.dialogInfoIndex == 27 && contentIndex >= currentGroup.Count)
            {
                StartCoroutine(InvokeDisplayDialogCoroutine(3.5f));
                StartCoroutine(SlideshowGuiderUI());

                GameManager.Instance.dialogInfoIndex++;
            }
            else if (GameManager.Instance.dialogInfoIndex == 28 && contentIndex >= currentGroup.Count)
            {
                UIManager.Instance.GuiderUI[11].SetActive(true);
            }
            else
            {
                GameManager.Instance.dialogInfoIndex++;
            }

            contentIndex = 0;
            UIManager.Instance.ShowDialog();
            GameManager.Instance.canControlCaiXiang = true;
        }
        else
        {
            DialogInfo dialogInfo = currentGroup[contentIndex];
            UIManager.Instance.ShowDialog(dialogInfo.content, dialogInfo.name);
            contentIndex++;
        }
        num++;
        Debug.Log("第" + num + "次触发DisPlayDialog()");
    }

    public void SetContentIndex()
    {
        contentIndex = dialogInfoList[GameManager.Instance.dialogInfoIndex].infos.Count;
    }

    public void ShowCurrentDialog()
    {
        DialogInfo dialogInfo = dialogInfoList[GameManager.Instance.dialogInfoIndex].infos[contentIndex];
        UIManager.Instance.ShowDialog(dialogInfo.content, dialogInfo.name);
    }
    /// <summary>
    /// 修改地图地标的跳转场景名（加固空判断，避免空引用）
    /// </summary>
    public void ChangeLandmarkScene(string landmarkName, string newSceneName)
    {
        // 1. 先检查 MapUICOntroller 单例是否存在
        if (MapUICOntroller.Instance == null)
        {
            Debug.LogError("MapUICOntroller 单例不存在！请确保场景中有挂载 MapUICOntroller 的物体");
            return;
        }

        // 2. 检查配置表是否赋值
        if (MapUICOntroller.Instance.landmarkConfig == null)
        {
            Debug.LogError("MapUICOntroller 的 landmarkConfig 未赋值！请拖拽配置表到 Inspector");
            return;
        }

        // 3. 查找对应地标配置
        LandmarkConfig config = MapUICOntroller.Instance.landmarkConfig.GetConfig(landmarkName);

        // 4. 最后修改场景名
        if (config != null)
        {
            config.nextSceneName = newSceneName;
            Debug.Log($"✅ 成功修改【{landmarkName}】跳转场景为：{newSceneName}");
        }
        else
        {
            Debug.LogError($"❌ 配置表中未找到地标：{landmarkName}，请检查配置表和物体名是否一致");
        }
    }
    private Coroutine _slideshowCoroutine;

    /// <summary>
    /// 幻灯片循环播放 GuiderUI [8], [9], [10]
    /// </summary>
    private IEnumerator SlideshowGuiderUI()
    {
        int[] uiIndices = new int[] { 8, 9, 10 };
        int currentIndex = 0;

        // 记录这三张图片在父节点中的最大层级索引
        int maxSiblingIndex = -1;

        // 初始化时先把它们全部隐藏，并找出它们原有结构中的最高显示层级
        foreach (int idx in uiIndices)
        {
            int siblingIdx = UIManager.Instance.GuiderUI[idx].transform.GetSiblingIndex();
            if (siblingIdx > maxSiblingIndex)
            {
                maxSiblingIndex = siblingIdx;
            }
            UIManager.Instance.GuiderUI[idx].SetActive(false);
        }

        // 先显示并且渐入第一张图片
        GameObject previousUI = UIManager.Instance.GuiderUI[uiIndices[currentIndex]];
        previousUI.transform.SetSiblingIndex(maxSiblingIndex);
        ActiveController.Instance.FadeInAndActivate(previousUI, 0f, 1f);

        while (true)
        {
            // 停留展示3秒
            yield return new WaitForSeconds(3f);

            // 获取下一张图片的索引
            currentIndex = (currentIndex + 1) % uiIndices.Length;
            GameObject currentUI = UIManager.Instance.GuiderUI[uiIndices[currentIndex]];

            // 核心修复：不使用 SetAsLastSibling() 避免盖住其他UI
            // 而是将其设置为这三个图片组中允许的最高层级
            currentUI.transform.SetSiblingIndex(maxSiblingIndex);

            // 开始渐显下一张图片 (在此过程中，前一张图片 previousUI 仍处于完全激活状态)
            ActiveController.Instance.FadeInAndActivate(currentUI, 0f, 1f);

            // 等待当前图片的渐变淡入动画播放完毕 (1秒)
            yield return new WaitForSeconds(1f);

            // 新图片完全显示出来后，再把被盖在下方的前一张图隐藏
            previousUI.SetActive(false);

            // 将当前图片标记为“前一张”以便下次循环使用
            previousUI = currentUI;
        }
    }
}

        // 基础对话信息（面板可编辑）
        [System.Serializable]
public class DialogInfo
{
    public string name;
    [TextArea(2, 5)]
    public string content;
    public AudioClip[] audios; // 音频拖拽区
}