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
        var screenW = (float)Screen.width;
        var screenH = (float)Screen.height;

        var label = GUI.skin.label;
        label.alignment = TextAnchor.MiddleCenter;

        if (IsGameOver)
        {
            // Big centred win/lose message, bold with dark outline/shadow.
            label.fontSize = Tuning.MessageFontSize;
            label.fontStyle = FontStyle.Bold;

            var rect = new Rect(0f, screenH * 0.35f, screenW, screenH * 0.2f);

            GUI.color = Color.black;
            var shadowRect = rect;
            shadowRect.position += new Vector2(-2f, -2f);
            GUI.Label(shadowRect, Message);
            shadowRect.position += new Vector2(4f, 0f);
            GUI.Label(shadowRect, Message);
            shadowRect.position += new Vector2(-4f, 4f);
            GUI.Label(shadowRect, Message);
            shadowRect.position += new Vector2(4f, 0f);
            GUI.Label(shadowRect, Message);

            GUI.color = Color.white;
            GUI.Label(rect, Message);

            // Restart hint.
            label.fontSize = 30;
            label.fontStyle = FontStyle.Normal;
            var hintRect = new Rect(0f, screenH * 0.6f, screenW, 40f);
            GUI.color = Color.white;
            GUI.Label(hintRect, "Press R to restart");
        }
        else
        {
            // Timer.
            label.fontSize = 30;
            label.fontStyle = FontStyle.Normal;
            var timerRect = new Rect(0f, 10f, screenW, 40f);
            GUI.color = Color.white;
            GUI.Label(timerRect, Message);
        }

        GUI.color = Color.white;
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
