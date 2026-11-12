using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Vector3 _basePosition;
    void Awake() => _basePosition = transform.position;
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
        transform.position = _basePosition + Vector3.up * (evt.PulseIntensity * 0.5f);
        Invoke(nameof(ResetPosition), 0.15f);
    }
    private void ResetPosition()
    {
        transform.position = _basePosition;
    }
}
