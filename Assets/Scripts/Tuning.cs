using UnityEngine;

public static class Tuning
{
    /// <summary>Top speed in world units per second.</summary>
    public const float MaxSpeed = 8f;

    /// <summary>Forward/reverse acceleration in world units per second squared.</summary>
    public const float Acceleration = 12f;

    /// <summary>Braking strength applied when holding S/Down while moving forward.</summary>
    public const float BrakeStrength = 18f;

    /// <summary>Steering speed in degrees per second.</summary>
    public const float TurnSpeed = 360f;

    /// <summary>Coasting drag per second; kart slows to a stop with no throttle.</summary>
    public const float Drag = 4f;

    /// <summary>Minimum steering factor at a standstill (0..1) so the kart stays drivable at low speed.</summary>
    public const float MinTurnSpeedFactor = 0.3f;

    /// <summary>Countdown timer in seconds before the player loses.</summary>
    public const float TimeLimit = 60f;

    /// <summary>Kart start / restart position.</summary>
    public static readonly Vector2 StartPosition = new Vector2(0f, 0f);
}
