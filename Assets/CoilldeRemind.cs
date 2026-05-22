using UnityEngine;

public class CoilldeRemind : MonoBehaviour
{
    public GameObject reminder;
     void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            reminder.SetActive(true);
        }
    }
     void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            reminder.SetActive(false);
        }
    }
   
}
