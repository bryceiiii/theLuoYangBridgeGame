using UnityEngine;
using UnityEngine.UI;
public class AllRubblePlaced : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TriggerRemind()
    {
        // 更健壮的查找与获取 Image：先 Find，再判空，再 TryGetComponent
        Image boatUI = null;
        var boatObj = GameObject.Find("BoatBridgeUI");
        if (boatObj != null)
        {
            boatObj.TryGetComponent<Image>(out boatUI);
        }

        Image bridgeStoneUI = null;
        var bridgeObj = GameObject.Find("BridgeStoneUI");
        if (bridgeObj != null)
        {
            bridgeObj.TryGetComponent<Image>(out bridgeStoneUI);
        }

        if (boatUI != null)
        {
            ActiveController.Instance.StartPulse(boatUI);
        }
        else if (bridgeStoneUI != null)
        {
            ActiveController.Instance.StartPulse(bridgeStoneUI,totalDuration :8f);
        }
        ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[0].gameObject, 1f);
        ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[0].gameObject, 7.5f);
        ActiveController.Instance.ActivateWithDelay(UIManager.Instance.GuiderUI[1].gameObject, 1f);
        ActiveController.Instance.DeactivateWithDelay(UIManager.Instance.GuiderUI[1].gameObject, 7.5f);

    }
}
