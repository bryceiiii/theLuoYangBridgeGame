using UnityEngine;
using UnityEngine.UI;
public class UIFadeAssistant : MonoBehaviour

{
    public Image targetImage;
    public bool PlayOnAwake = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Debug.Log("ok");
        if (PlayOnAwake)
        {
            targetImage.gameObject.SetActive(true);
        }
    }
}
