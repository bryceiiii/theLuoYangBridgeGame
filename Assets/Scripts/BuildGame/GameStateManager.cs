using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine.Events;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    // 配置参数
    public int totalRubble = 7;          // 抛石总数
    public int totalPierPositions = 3;   // 桥墩位置总数
    //public float gameTimeLimit = 120f;   // 超时时间

    // 状态变量
    private int _placedRubble = 0;
    private Dictionary<string, PlaceableType> _pierPosMap = new();
    private HashSet<string> _oysterMarked = new();
    //private float _gameTimer;
    private bool _isGameOver = false;
    // 🔥 新增：标记抛石是否已全部放置（防止重复触发）
    private bool _hasAllRubblePlaced = false;
    // 🔥 新增：标记桥墩位置是否已全部放置（防止重复触发）
    private bool _hasAllPiersPlaced = false;

    // 事件
    public UnityEvent OnGameWin;
    public UnityEvent<string> OnGameLose;
    // 🔥 新增：抛石全部放置完成事件（面板可绑定逻辑）
    public UnityEvent OnAllRubblePlaced;
    // 🔥 新增：当所有桥墩位置都放置了桥墩（无论方形或舟形）时触发
    public UnityEvent OnAllPiersPlaced;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        //_gameTimer = gameTimeLimit;
    }

    //void Update()
    //{
    //    if (_isGameOver) return;

    //    // 超时直接失败
    //    _gameTimer -= Time.deltaTime;
    //    if (_gameTimer <= 0)
    //    {
    //        TriggerGameLose("时间耗尽，修桥失败！");
    //    }
    //}

    // 放置校验
    public bool CanPlaceObject(PlaceableType type, string posId)
    {
        if (_isGameOver) return false;

        // 没放完抛石不能放桥墩
        if (type != PlaceableType.Rubble && _placedRubble < totalRubble)
        {
            UIManager.Instance.GuiderUI[5].SetActive(true);
            ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[5], 2f);
            Debug.LogWarning("请先放置完所有抛石！");
            return false;
        }

        // 桥墩位置重复
        if (type == PlaceableType.SquarePier || type == PlaceableType.BoatPier)
        {
            if (_pierPosMap.ContainsKey(posId))
            {
                UIManager.Instance.GuiderUI[6].SetActive(true);
                ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[6], 2f);
                Debug.LogWarning($"此位置已放置桥墩！(当前放入的类型: {type})");
                return false;
            }
        }

        return true;
    }

    // 注册放置
    public void RegisterPlaced(PlaceableType type, string posId)
    {
        if (_isGameOver) return;

        if (type == PlaceableType.Rubble)
        {
            _placedRubble = Mathf.Min(_placedRubble + 1, totalRubble);

            // 🔥 核心：放置完所有抛石时触发逻辑
            if (_placedRubble >= totalRubble && !_hasAllRubblePlaced)
            {
                _hasAllRubblePlaced = true;
                OnAllRubblePlaced?.Invoke();
                Debug.Log("✅ 所有抛石已放置完成！触发自定义逻辑");
            }
        }
        else if (type == PlaceableType.BoatPier || type == PlaceableType.SquarePier)
        {
            _pierPosMap[posId] = type;

            // 🔥 新增：当所有桥墩位置都放置了桥墩（无论类型）时触发事件
            if (_pierPosMap.Count >= totalPierPositions && !_hasAllPiersPlaced)
            {
                _hasAllPiersPlaced = true;
                OnAllPiersPlaced?.Invoke();
                Debug.Log("✅ 所有桥墩位置已放置桥墩！触发自定义逻辑");
            }
        }
    }

    // 标记牡蛎
    public void MarkOyster(PlaceableObject po, GameObject go)
    {
        if (_isGameOver) return;

        string id = po.positionID;
        if (po.oysterSprite == null)
        {
            Debug.LogError("未配置牡蛎Sprite");
            return;
        }

        SpriteRenderer sr = go.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = po.oysterSprite;

            if (!_oysterMarked.Contains(id))
            {
                _oysterMarked.Add(id);
                Debug.Log($"已标记牡蛎：{id}");
                CheckGameEndAfterAllMarked();
            }
        }
        else
        {
            Debug.LogError("无SpriteRenderer");
        }
    }

    // 全部标记完牡蛎后判定游戏结束
    void CheckGameEndAfterAllMarked()
    {
        int totalNeedMark = totalRubble + totalPierPositions;
        int currentMarked = _oysterMarked.Count;

        if (currentMarked < totalNeedMark)
        {
            Debug.Log($"已标记牡蛎：{currentMarked}/{totalNeedMark}，继续游戏");
            return;
        }

        if (_isGameOver) return;

        int markedRubbleCount = _oysterMarked.Count(s => s.StartsWith("Rubble", StringComparison.OrdinalIgnoreCase));
        bool rubbleOk = _placedRubble >= totalRubble && markedRubbleCount >= totalRubble;

        bool pierAllBoat = _pierPosMap.Count == totalPierPositions && _pierPosMap.Values.All(t => t == PlaceableType.BoatPier);
        bool pierOysterOk = _pierPosMap.Keys.All(k => _oysterMarked.Contains(k));
        bool pierOk = pierAllBoat && pierOysterOk;

        bool isWin = rubbleOk && pierOk;

        if (isWin)
        {
            TriggerGameWin();
        }
        else
        {
            TriggerGameLose("桥墩或抛石未按正确要求建造，修桥失败！");
        }
    }

    // 胜利
    void TriggerGameWin()
    {
        if (_isGameOver) return;
        _isGameOver = true;
        Debug.Log("🎉 修桥成功！游戏胜利");
        OnGameWin.Invoke();
        DisableAllDragger();
    }

    // 失败
    public void TriggerGameLose(string reason)
    {
        if (_isGameOver) return;
        _isGameOver = true;
        Debug.Log($"❌ 游戏失败：{reason}");
        OnGameLose.Invoke(reason);
        DisableAllDragger();
    }

    // 禁用拖拽
    void DisableAllDragger()
    {
        OysterDragger[] oysterDraggers = FindObjectsByType<OysterDragger>(FindObjectsSortMode.None);
        foreach (var d in oysterDraggers) d.enabled = false;

        UIDragAndTrigger[] objDraggers = FindObjectsByType<UIDragAndTrigger>(FindObjectsSortMode.None);
        foreach (var d in objDraggers) d.enabled = false;
    }

    // 重置游戏
    public void ResetGame()
    {
        _isGameOver = false;
        _placedRubble = 0;
        _pierPosMap.Clear();
        _oysterMarked.Clear();
        //_gameTimer = gameTimeLimit;
        // 🔥 重置抛石完成标记
        _hasAllRubblePlaced = false;
        // 🔥 重置桥墩完成标记
        _hasAllPiersPlaced = false;

        foreach (var d in FindObjectsByType<OysterDragger>(FindObjectsSortMode.None)) d.enabled = true;
        foreach (var d in FindObjectsByType<UIDragAndTrigger>(FindObjectsSortMode.None)) d.enabled = true;

        Debug.Log("游戏已重置");
    }
}