using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class KartController : MonoBehaviour
{
    // The kart drives along its local Y axis (transform.up). Draw the sprite
    // facing upward and do not freeze rotation on its Rigidbody2D.
    //
    // Reads keys directly via Keyboard.current:
    //   W / UpArrow   = accelerate forward
    //   S / DownArrow = brake while moving forward, then reverse
    //   A / LeftArrow = steer left
    //   D / RightArrow = steer right
    //
    // All numbers live in Tuning.cs; nothing here is hard-coded.

    private Rigidbody2D _rb2d;

    void Awake()
    {
        _rb2d = GetComponent<Rigidbody2D>();

        // Top-down: gravity must not pull the kart "down" the screen.
        _rb2d.gravityScale = 0f;
        _rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void FixedUpdate()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        float vertical = 0f;
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            vertical = 1f;
        }
        else if (Keyboard.current.sKey.isPressed ||
                 Keyboard.current.downArrowKey.isPressed)
        {
            vertical = -1f;
        }

        float horizontal = 0f;
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1f;
        }
        else if (Keyboard.current.aKey.isPressed ||
                 Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1f;
        }

        float forwardSpeed = Vector2.Dot(_rb2d.linearVelocity, transform.up);

        // W / Up = accelerate. S / Down = brake while moving forward, then reverse.
        if (vertical > 0f)
        {
            _rb2d.linearVelocity += ((Vector2)transform.up) *
                (vertical * Tuning.Acceleration * Time.fixedDeltaTime);
        }
        else if (vertical < 0f)
        {
            if (forwardSpeed > 0f)
            {
                // Brake straight against current forward motion.
                _rb2d.linearVelocity -= ((Vector2)transform.up) *
                    (Tuning.BrakeStrength * Time.fixedDeltaTime);
            }
            else
            {
                // Reverse gear.
                _rb2d.linearVelocity += ((Vector2)transform.up) *
                    (vertical * Tuning.Acceleration * Time.fixedDeltaTime);
            }
        }

        // Coasting drag: kart slows to a stop when no throttle is held.
        _rb2d.linearVelocity *=
            Mathf.Max(0f, 1f - Tuning.Drag * Time.fixedDeltaTime);

        // Cap the top speed in any direction.
        float maxSqr = Tuning.MaxSpeed * Tuning.MaxSpeed;
        if (_rb2d.linearVelocity.sqrMagnitude > maxSqr)
        {
            _rb2d.linearVelocity = _rb2d.linearVelocity.normalized * Tuning.MaxSpeed;
        }

        // A / D or Left / Right = steer (degrees per second). Steering eases
        // down at low speed but never fully locks, so the kart stays drivable.
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / Tuning.MaxSpeed);
        float turnFactor = Mathf.Max(Tuning.MinTurnSpeedFactor, speedFactor);
        float turn = horizontal * Tuning.TurnSpeed * Time.fixedDeltaTime * turnFactor;
        _rb2d.MoveRotation(_rb2d.rotation + turn);
    }

    /// <summary>Teleports the kart back to the start and stops it.
    /// Called by GameManager on restart; does not change normal driving.</summary>
    public void ResetToStart()
    {
        transform.position = Tuning.StartPosition;
        transform.rotation = Quaternion.Euler(Tuning.StartRotation);
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            HandleBarrierHit();
        }
    }

    /// <summary>Triggers the lose state when the kart hits a barrier.
    /// Public so tests can invoke it without a real Collision2D.</summary>
    public void HandleBarrierHit()
    {
        GameManager.Instance?.Lose();
    }
}
