using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI attemptText;

    private float timer = 0f;
    private int attempts = 0;
    private bool running = false;

    public void StartTimer()
    {
        timer = 0f;
        running = true;
    }

    public void StopTimer()
    {
        running = false;
    }

    public void IncrementAttempt()
    {
        attempts++;
        UpdateAttemptText();
    }

    void Update()
    {
        if (running)
        {
            timer += Time.deltaTime;
            UpdateTimerText();
        }
    }

    void UpdateTimerText()
    {
        timerText.text = $"Time: {timer:F2}s";
    }

    void UpdateAttemptText()
    {
        attemptText.text = $"Attempts: {attempts}";
    }
}
