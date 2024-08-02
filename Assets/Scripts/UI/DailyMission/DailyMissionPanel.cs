using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DailyMissionPanel : MonoBehaviour
{
    [SerializeField] private int targetHour = 1;
    [SerializeField] private TMP_Text countdownText;

    private float timeRemaining;
    private bool timerIsRunning = false;

    private 
    // Start is called before the first frame update
    void Start()
    {
        SetCountdownToSpecificTime();
        timerIsRunning = true;
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateCountdownText();
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateCountdownText();
            }
        }
    }

    private void SetCountdownToSpecificTime()
    {
        // Calculate time remaining until the target hour in UTC
        System.DateTime utcNow = System.DateTime.UtcNow;
        System.DateTime nextTargetTime = utcNow.Date.AddHours(targetHour);

        if (utcNow >= nextTargetTime)
        {
            nextTargetTime = nextTargetTime.AddDays(1);
        }

        timeRemaining = (float)(nextTargetTime - utcNow).TotalSeconds;  // Get total seconds remaining
    }

    private void UpdateCountdownText()
    {
        // Format time remaining as hours, minutes, and seconds
        int hours = (int)(timeRemaining / 3600);
        int minutes = (int)((timeRemaining % 3600) / 60);
        int seconds = (int)(timeRemaining % 60);

        countdownText.text = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}
