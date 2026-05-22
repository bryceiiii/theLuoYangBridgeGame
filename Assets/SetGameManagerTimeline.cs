using UnityEngine;
using UnityEngine.Playables;

public class SetGameManagerTimeline : MonoBehaviour
{
    public PlayableDirector ZoomIn;
    public PlayableDirector ZoomOut;
    private void Awake()
    {
        GameManager.Instance.RiverDialogEnd = ZoomOut;
        GameManager.Instance.ZoomCamera = ZoomIn;
    }
    
    
}
