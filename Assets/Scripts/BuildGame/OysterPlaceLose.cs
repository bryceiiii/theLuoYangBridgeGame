using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OysterPlacelose : MonoBehaviour
{
    public float dialogWaitTimes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void lose()
    {
        ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[2].gameObject, 1f);
        ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[2].transform.GetChild(0).gameObject, 4.5f);
        GameStateManager.Instance.ResetGame();
        StartCoroutine(ScenceReload(10f));
        
    }

    private IEnumerator ScenceReload(float time)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }
}
