using System;
using UnityEngine;

public class ColorSubscriber : MonoBehaviour
{

    private SpriteRenderer _spriteRenderer;
    
    void Awake () => _spriteRenderer = GetComponent<SpriteRenderer>();


    void OnEnable()
    {
        EventBus.Subscribe<ShapeEvents>(OnShapePulse);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<ShapeEvents>(OnShapePulse);
    }

    private void OnShapePulse(ShapeEvents shapeEvents)
    {
        _spriteRenderer.color = shapeEvents.targetColor;
    }
}
