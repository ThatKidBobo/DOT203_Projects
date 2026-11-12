using System;
using UnityEngine;

public class RotateSubscriber : MonoBehaviour
{
    private float _rotateCube;

    void OnEnable()
    {
        EventBus.Subscribe<ShapeRotateEvents>(OnShapePulse);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<ShapeRotateEvents>(OnShapePulse);
    }

    private void OnShapePulse(ShapeRotateEvents shapeEvents)
    {
        _rotateCube += shapeEvents.rotateStep;
        transform.rotation = Quaternion.Euler(0f, 0f, _rotateCube);
    }
}