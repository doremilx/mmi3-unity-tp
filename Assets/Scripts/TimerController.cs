using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    // TODO: Add starting time
    [SerializeField] private float startingTime = 60f;

    // TODO: Add reference to TextMeshProUGUI
    [SerializeField] private TextMeshProUGUI timerText;

    private float currentTime;
    private bool isPaused = false;

    void Start()
    {
        currentTime = startingTime;
        UpdateTimerDisplay();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused)
            return;

        // TODO: Decrement time
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0f)
            {
                currentTime = 0f;
            }
        }

        // TODO: Set time into TextMeshProUGUI
        UpdateTimerDisplay();
    }

    // TODO: Add method to pause/resume the timer (if you have time)
    public void TogglePause()
    {
        isPaused = !isPaused;
    }

    public void PauseTimer()
    {
        isPaused = true;
    }

    public void ResumeTimer()
    {
        isPaused = false;
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        timerText.text = Mathf.CeilToInt(currentTime).ToString();
    }
}