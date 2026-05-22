using QuizSystem;
using UnityEngine;
using System.Collections;

public class testQuiz : MonoBehaviour
{
    public float delaySeconds = 2f; // µÈ´ýµÄÃëÊý
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Wait(delaySeconds));
    }

    
    IEnumerator Wait(float second)
    {
        yield return new WaitForSeconds(2);
        QuizManager.Instance.StartQuiz();
    }
}
