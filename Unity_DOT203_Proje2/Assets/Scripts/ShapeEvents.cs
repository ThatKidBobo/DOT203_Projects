using UnityEngine;

public struct ShapeEvents
{
    public readonly Color targetColor;
    public readonly float pulseIntensity;

    public ShapeEvents(Color TargetColor, float PulseIntensity)
    {
        this.targetColor = TargetColor;
        this.pulseIntensity = PulseIntensity;
    }
}
