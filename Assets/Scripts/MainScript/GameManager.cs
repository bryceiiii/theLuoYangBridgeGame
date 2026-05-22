using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using System.Collections;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool canControlCaiXiang = true;
    public NPCDialog npc; // 场景中全局的NPCDialog（备用）
    public int dialogInfoIndex = 0;//第几段对话
    public PlayableDirector RiverDialogEnd;
    public PlayableDirector ZoomCamera;
    public int collisionTotalCount = 0;



    // ✅ 核心：定义currentTalkNPC（当前玩家可交互的NPC对话组件）
    //public NPCDialog currentTalkNPC;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // 场景加载完成后自动调用
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"新场景加载完成：{scene.name}，正在自动查找NPCDialog...");
        FindAndAssignNPCDialog();
        // 场景切换后重置当前交互NPC
        //currentTalkNPC = null;
    }

    // 自动查找并赋值场景中的NPCDialog（全局备用）
    public void FindAndAssignNPCDialog()
    {
        NPCDialog foundNPC = FindAnyObjectByType<NPCDialog>();
        if (foundNPC != null)
        {
            npc = foundNPC;
            Debug.Log($"✅ 成功找到NPCDialog：{foundNPC.gameObject.name}");
        }
        else
        {
            Debug.LogError("❌ 当前场景无NPCDialog组件！");
        }
    }

    //// ✅ 新增：绑定当前可交互的NPC（由NPC的碰撞体触发调用）
    //public void SetCurrentTalkNPC(NPCDialog targetNPC)
    //{
    //    currentTalkNPC = targetNPC;
    //    Debug.Log($"🔔 已绑定当前可对话NPC：{targetNPC.gameObject.name}");
    //}

    //// ✅ 新增：解除当前可交互的NPC（离开碰撞范围时调用）
    //public void ClearCurrentTalkNPC()
    //{
    //    currentTalkNPC = null;
    //    Debug.Log($"🔔 已解除当前对话NPC绑定");
    //}
    
    //public void ReplaceMapScene(string sceneName,string NextsceneName)
    //{

    //    GameObject.Find("sceneName").GetComponent<SceneLoader>().nextSceneName = NextsceneName;

    //}
    
    //public void LoadNewScene(string sceneName, string NextsceneName)
    //{
    //    StartCoroutine(StartLoadNewScene(sceneName, NextsceneName));

    //}
    //IEnumerator StartLoadNewScene(string sceneName, string NextsceneName)
    //{
    //    // 异步加载新场景
    //    AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Map");
    //    // 等待加载完成
    //    yield return asyncLoad;

    //    // 加载完成后 → 这里的 Find() 才是找新场景物体
    //    GameObject.Find("sceneName").GetComponent<SceneLoader>().nextSceneName = NextsceneName;
    //}

    public void AddCollisionCount()
    {
        collisionTotalCount++;
        Debug.Log($"GameManager：总碰撞次数 {collisionTotalCount}");
    }

    public void SetContentIndex()
    {
        if (npc != null)
        {
            npc.SetContentIndex();
        }
        else
        {
            Debug.LogError("GameManager：NPCDialog未赋值，无法更新索引！");
        }
    }
}