using UnityEngine;

public struct ShapePulseEvent
{
    public readonly Color TargetColor;
    public readonly float PulseIntensity;
    public ShapePulseEvent(Color targetColor, float pulseIntensity)
    {
        TargetColor = targetColor;
        PulseIntensity = pulseIntensity;
    }
}

public struct ShapeRotateEvents
{
    public readonly float rotateStep;

    public ShapeRotateEvents(float rotateStep)
    {
        this.rotateStep = rotateStep;
    }
}