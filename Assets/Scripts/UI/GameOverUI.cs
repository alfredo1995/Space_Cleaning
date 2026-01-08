using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI newRecordText;
    [SerializeField] private GameObject newRecordIndicator;

    private RecordManager _recordManager;

    void OnEnable()
    {
        _recordManager = Object.FindFirstObjectByType<RecordManager>();
        
        if (_recordManager != null)
        {
            float currentScore = _recordManager.GetCurrentScore();
            float highScore = _recordManager.GetHighScore();
            
            if (finalScoreText != null)
            {
                finalScoreText.text = "PONTUAÇÃO FINAL\n" + currentScore.ToString("F1") + " KG";
            }

            if (highScoreText != null)
            {
                highScoreText.text = "MELHOR RECORDE\n" + highScore.ToString("F1") + " KG";
            }

            bool isNewRecord = currentScore >= highScore && currentScore > 0;
            
            if (newRecordText != null)
            {
                newRecordText.gameObject.SetActive(isNewRecord);
            }
            
            if (newRecordIndicator != null)
            {
                newRecordIndicator.SetActive(isNewRecord);
            }
        }
    }
}
