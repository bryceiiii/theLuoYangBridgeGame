using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    // 拖入你的“重新开始”按钮
    public Button restartButton;

    void Start()
    {
        // 给按钮添加点击事件
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
    }

    /// <summary>
    /// 重新加载当前场景 = 重启游戏
    /// </summary>
    public void OnRestartClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("? 游戏已重新开始！");
    }
}