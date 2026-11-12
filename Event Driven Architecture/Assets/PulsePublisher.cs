using UnityEngine;
using UnityEngine.InputSystem;

public class PulsePublisher : MonoBehaviour
{
    [SerializeField] private float intensity = 1.5f;

    [SerializeField] private float rotateStep = 45f;
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TriggerPulse();
        }
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            EventBus.Publish(new ShapeRotateEvents(rotateStep));
        }
    }

    // Update is called once per frame
    private void TriggerPulse()
    {
        Color randomColor = new Color(Random.value, Random.value, Random.value);
        EventBus.Publish(new ShapePulseEvent(randomColor, intensity));
    }
}
