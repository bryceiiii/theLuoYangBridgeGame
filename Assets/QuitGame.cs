using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void QuitTheGame()
    {
#if UNITY_EDITOR
        Debug.Log("ÍË³öÓÎÏ·");
#else
        Application.Quit();
#endif
    }
}
