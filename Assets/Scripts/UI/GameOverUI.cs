using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI newRecordText;
    [SerializeField] private GameObject newRecordIndicator;
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private GameObject nameInputPanel;

    private RecordManager _recordManager;
    private float _currentScore;

    void OnEnable()
    {
        _recordManager = Object.FindFirstObjectByType<RecordManager>();
        
        if (_recordManager != null)
        {
            _currentScore = _recordManager.GetCurrentScore();
            float highScore = _recordManager.GetHighScore();
            
            if (finalScoreText != null)
            {
                finalScoreText.text = "PONTUAÇÃO FINAL\n" + _currentScore.ToString("F1") + " KG";
            }

            if (highScoreText != null)
            {
                highScoreText.text = "MELHOR RECORDE\n" + highScore.ToString("F1") + " KG";
            }

            bool isNewRecord = _currentScore >= highScore && _currentScore > 0;
            
            if (newRecordText != null)
            {
                newRecordText.gameObject.SetActive(isNewRecord);
            }
            
            if (newRecordIndicator != null)
            {
                newRecordIndicator.SetActive(isNewRecord);
            }

            CheckIfShouldShowNameInput();
        }
    }

    private void CheckIfShouldShowNameInput()
    {
        if (LeaderboardManager.Instance != null)
        {
            bool isTopScore = LeaderboardManager.Instance.IsTopScore(_currentScore);
            
            if (nameInputPanel != null)
            {
                nameInputPanel.SetActive(isTopScore && _currentScore > 0);
            }
        }
    }

    public void OnSubmitName()
    {
        if (playerNameInput != null && LeaderboardManager.Instance != null)
        {
            string playerName = playerNameInput.text.Trim();
            
            if (string.IsNullOrWhiteSpace(playerName))
            {
                playerName = "Jogador";
            }

            LeaderboardManager.Instance.AddScore(playerName, _currentScore);
            
            if (nameInputPanel != null)
            {
                nameInputPanel.SetActive(false);
            }

            Debug.Log($"Nome enviado: {playerName} com pontuação {_currentScore:F1} KG");
        }
    }

    public void OnSkipName()
    {
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.AddScore("Jogador", _currentScore);
        }

        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(false);
        }
    }
}
