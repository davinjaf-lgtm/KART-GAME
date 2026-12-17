using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Kart references")]
    public Transform KartTransform;
    public Rigidbody2D KartRigidbody;

    private float _timeRemaining;

    public bool IsGameOver { get; private set; }
    public string Message { get; private set; }

    void Awake()
    {
        Instance = this;
        _timeRemaining = Tuning.TimeLimit;
        Message = $"Time: {_timeRemaining:F1}s";
        IsGameOver = false;
    }

    void Update()
    {
        // R restarts at any time, win or lose or mid-race.
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        if (IsGameOver)
        {
            return;
        }

        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            Lose();
            return;
        }

        Message = $"Time: {_timeRemaining:F1}s";
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10f, 10f, 400f, 100f));
        GUILayout.Label(Message);
        if (IsGameOver)
        {
            GUILayout.Label("Press R to restart");
        }
        GUILayout.EndArea();
    }

    public void Win()
    {
        IsGameOver = true;
        Message = "You win";
    }

    public void Lose()
    {
        IsGameOver = true;
        Message = "You lose";
    }

    public void Restart()
    {
        _timeRemaining = Tuning.TimeLimit;
        IsGameOver = false;
        Message = $"Time: {_timeRemaining:F1}s";

        if (KartTransform != null)
        {
            KartTransform.position = Tuning.StartPosition;
        }
        if (KartRigidbody != null)
        {
            KartRigidbody.linearVelocity = Vector2.zero;
            KartRigidbody.angularVelocity = 0f;
            KartRigidbody.rotation = 0f;
        }

        var kart = KartTransform?.GetComponent<KartController>();
        kart?.ResetToStart();
    }
}
