using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AllPierPlaced : MonoBehaviour
{   
    private Image _pulsingImage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TriggerRemind()
    {
        _pulsingImage = GameObject.Find("OysterMini")?.GetComponent<Image>();
        ActiveController.Instance.StartPulse(_pulsingImage);
        //ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[3].gameObject, 1f);
        //ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[3].gameObject, 4.5f);
        //ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[1].gameObject, 1f);
        //ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[1].gameObject, 4.5f);
        ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[4].gameObject, 1f);
        ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[4].gameObject, 6.5f);
    }

    
}
