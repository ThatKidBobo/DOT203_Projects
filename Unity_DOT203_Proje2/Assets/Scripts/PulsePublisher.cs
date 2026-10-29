using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class PulsePublisher : MonoBehaviour
{
    private float intensity = 1.5f;
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TriggerPulse();
        }
        
    }

    private void TriggerPulse()
    {
        Color randomColor = new Color(Random.value, Random.value, Random.value);
        EventBus.Publish(new ShapeEvents(randomColor, intensity));
    }
}
