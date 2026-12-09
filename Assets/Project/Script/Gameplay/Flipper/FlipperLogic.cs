using System;

//faisaint une struct, c'est plus leger
//limite une data en sah
[Serializable]
public class FlipperSettings
{
    public float hitSpeed = 1400f;
    public float returnSpeed = -800f;
    public float maxTorque = 400f;
}

public class FlipperLogic
{
    //pk tu fais pas le new ici ? ça le separe du runtime
    private readonly FlipperSettings settings;
    public bool IsPressed { get; private set; }

    public FlipperLogic(FlipperSettings settings) => this.settings = settings;

    //il faudrait que ce soit lui qui se connecte au event directement
    public void SetPressed(bool pressed) => IsPressed = pressed;
    
    //parfait ça ! la tu fait la separation, la logique te sert au calcul et le runtime reagit
    public float GetMotorSpeed(float directionSign)
        => (IsPressed ? settings.hitSpeed : settings.returnSpeed) * directionSign;

    public float MaxTorque => settings.maxTorque;
}