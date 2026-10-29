using UnityEngine;

public class JumpSubscriber : MonoBehaviour
{
    private Vector3 _basePosition;
    
    void Awake () => _basePosition = transform.position;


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
        transform.position = _basePosition +  Vector3.up * shapeEvents.pulseIntensity * 0.5f;
        Invoke(nameof(ResetPosition), 0.15f);
    }

    private void ResetPosition()
    {
        transform.position = _basePosition;
    }
}
