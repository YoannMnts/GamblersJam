using System;

[Serializable]
public class FlipperSettings
{
    public float hitSpeed = 1400f;
    public float returnSpeed = -800f;
    public float maxTorque = 400f;
}

public class FlipperLogic
{
    private readonly FlipperSettings settings;
    public bool IsPressed { get; private set; }

    public FlipperLogic(FlipperSettings settings) => this.settings = settings;

    public void SetPressed(bool pressed) => IsPressed = pressed;

    public float GetMotorSpeed(float directionSign)
        => (IsPressed ? settings.hitSpeed : settings.returnSpeed) * directionSign;

    public float MaxTorque => settings.maxTorque;
}