using UnityEngine;
using TMPro;

public class TimeVictory : MonoBehaviour
{
    public float timeToWin = 120f;
    public TextMeshProUGUI timerText;

    private bool _timeEnded = false;

    void Update()
    {
        if (timeToWin > 0 && !_timeEnded)
        {
            timeToWin -= Time.deltaTime;
            UpdateTimerDisplay();

            if (timeToWin <= 0)
            {
                _timeEnded = true;
                timeToWin = 0;
                UpdateTimerDisplay();
                
                Debug.Log("Tempo acabou! Chamando Game Over...");
                
                if (WinLose.Instance != null)
                {
                    WinLose.Instance.GameOver();
                }
                else
                {
                    Debug.LogError("WinLose.Instance está NULL!");
                }
            }
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeToWin / 60);
            int seconds = Mathf.FloorToInt(timeToWin % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}