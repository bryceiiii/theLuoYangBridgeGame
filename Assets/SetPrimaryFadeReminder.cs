using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SetPrimaryFadeReminder : MonoBehaviour
{
    public Image targetImage;
    public float delayTime = 3f;
    public float pulseDuration = 6f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (targetImage != null)
        {
           StartCoroutine(Start());
        }
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(delayTime);
        if (targetImage != null)
        {
            ActiveController.Instance.StartPulse(targetImage, totalDuration: pulseDuration);
        }
    }
}
