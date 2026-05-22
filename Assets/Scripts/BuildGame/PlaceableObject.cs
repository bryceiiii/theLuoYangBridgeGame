using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    public PlaceableType objectType;
    public string positionID;
    public Sprite oysterSprite;     // 每个物体自己的牡蛎图
    public Sprite originalSprite;    // 原始图
    public bool isPlaced = false;
    void Awake()
    {
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) originalSprite = sr.sprite;
    }
}

public enum PlaceableType
{
    Rubble, SquarePier, BoatPier
}