using UnityEngine;

[DisallowMultipleComponent]
public class FixSpriteColor : MonoBehaviour
{
    [Header("统一动画颜色")]
    public Color spriteColor = Color.white;

    private SpriteRenderer _sr;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        _sr.color = spriteColor;
    }
}