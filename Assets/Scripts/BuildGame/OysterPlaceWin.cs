using UnityEngine;
using System.Collections;

public class OysterPlaceWin : MonoBehaviour
{
    public float dialogWaitTimes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Win()
    {
        StartCoroutine(ShowDialog(2.5f));

    }

   private IEnumerator ShowDialog(float time)
    {
        yield return new WaitForSeconds(time);
        GameManager.Instance.npc.DisplayDialog();

    }
}
