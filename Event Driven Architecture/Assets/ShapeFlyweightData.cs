using UnityEngine;

[CreateAssetMenu(fileName = "ShapeFlyweightData", menuName = "Scriptable Objects/ShapeFlyweightData")]
public class ShapeFlyweightData : ScriptableObject
{
    [Header("Ortak Görsel & Fizik Veri")]

    public Sprite ShapeSprite;
    public Color DefaultColor = Color.white;

    public float MoveSpeed 3f;
}
