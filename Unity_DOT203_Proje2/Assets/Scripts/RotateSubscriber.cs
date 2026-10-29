using System;
using UnityEngine;

public class RotateSubscriber : MonoBehaviour
{
    private float _rotateCube;


    private void Start()
    {
        _rotateCube = 0f;
    }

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
        _rotateCube += 5f;
        transform.rotation = Quaternion.Euler(0f, 0f, _rotateCube);
    }
}
