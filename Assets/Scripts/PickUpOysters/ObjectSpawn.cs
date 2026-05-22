using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawn : MonoBehaviour
{
    public Transform left;
    public Transform right;
    [Header("生成间隔时间")]
    public float betweenTime;
    [Header("初始延迟时间（启动后等待多久开始生成）")]
    public float startDelay = 4f; // 初始等待3秒，面板可修改
    private float count;
    public List<ObjectController> listObts;

    void Start()
    {
        // 核心修改：初始计时器赋值为延迟时间，等待3秒后再生成
        count = startDelay;
    }

    void Update()
    {
        if (count >= 0)
        {
            count -= Time.deltaTime;
            if (count <= 0)
            {
                Debug.Log("随机生成物体");
                CreateObjRandom();
                // 生成后重置为间隔时间
                count = betweenTime;
            }
        }
    }

    private void CreateObjRandom()
    {
        var range = Random.Range(0, listObts.Count);
        var objectController = listObts[range];

        var randomX = Random.Range(left.position.x, right.position.x);
        var vector2 = new Vector2(randomX, transform.position.y);

        var obj = Instantiate(objectController, gameObject.transform);
        obj.transform.position = vector2;
    }
}