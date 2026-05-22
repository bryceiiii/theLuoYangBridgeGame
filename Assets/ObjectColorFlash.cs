using UnityEngine;
using UnityEngine.UI;

public class ObjectColorFlash : MonoBehaviour
{
    public Image FlashObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Flash()
    {
        ActiveController.Instance.StartPulse(FlashObject);
    }
}
