using UnityEngine;
using TMPro;

public class TimeVictory : MonoBehaviour
{
    public float timeToWin = 120f; // 2 minutos
    public TextMeshProUGUI timerText;

    void Update()
    {
        if (timeToWin > 0)
        {
            timeToWin -= Time.deltaTime;
            timerText.text = "Tempo: " + Mathf.Ceil(timeToWin).ToString();

            if (timeToWin <= 0)
            {
                WinLose.Instance.Win(); // Venceu por tempo!
            }
        }
    }
}