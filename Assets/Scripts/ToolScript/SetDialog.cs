using UnityEngine;

public class SetDialog : MonoBehaviour
{
    public int index;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.dialogInfoIndex = index;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
