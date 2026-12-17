using UnityEngine;

public static class Tuning
{
    /// <summary>Top speed in world units per second.</summary>
    public const float MaxSpeed = 10f;

    /// <summary>Forward/reverse acceleration in world units per second squared.</summary>
    public const float Acceleration = 10f;

    /// <summary>Braking strength applied when holding S/Down while moving forward.</summary>
    public const float BrakeStrength = 5f;

    /// <summary>Steering speed in degrees per second.</summary>
    public const float TurnSpeed = 360f;

    /// <summary>Coasting drag per second; kart slows to a stop with no throttle.</summary>
    public const float Drag = 4f;

    /// <summary>Minimum steering factor at a standstill (0..1) so the kart stays drivable at low speed.</summary>
    public const float MinTurnSpeedFactor = 0.3f;

    /// <summary>Countdown timer in seconds before the player loses.</summary>
    public const float TimeLimit = 20f;

    /// <summary>Font size in pixels for the centered win/lose message.</summary>
    public const int MessageFontSize = 80;

    /// <summary>Kart start / restart position (full 3D).</summary>
    public static readonly Vector3 StartPosition = new Vector3(-0.87f, -3.68f, -0.1f);

    /// <summary>Kart start / restart rotation as Euler angles.</summary>
    public static readonly Vector3 StartRotation = new Vector3(1.399f, 178.095f, 270.103f);
}
