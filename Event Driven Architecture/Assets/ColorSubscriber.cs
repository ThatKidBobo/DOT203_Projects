using System;
using UnityEngine;

public class ColorSubscriber : MonoBehaviour
{
    private SpriteRenderer _renderer;
    void Awake() => _renderer = GetComponent<SpriteRenderer>();
    void OnEnable()
    {
        EventBus.Subscribe<ShapePulseEvent>(OnShapePulse);
    }
    void OnDisable()
    {
        EventBus.Unsubscribe<ShapePulseEvent>(OnShapePulse);
    }
    private void OnShapePulse(ShapePulseEvent evt)
    {
        _renderer.color = evt.TargetColor;
    }
}
