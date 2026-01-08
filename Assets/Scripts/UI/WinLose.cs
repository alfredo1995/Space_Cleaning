using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLose : MonoBehaviour
{
    public static WinLose Instance;

    [Header("UI Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("WinLose Instance criado!");
        }
        else
        {
            Debug.LogWarning("Já existe uma instância de WinLose!");
        }

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            Debug.Log("Game Over Panel desativado no Awake");
        }
    }

    public void Win()
    {
        SaveScore();
        Time.timeScale = 0f;
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void Lose()
    {
        SaveScore();
        Time.timeScale = 0f;
        if (losePanel != null) losePanel.SetActive(true);
    }

    public void GameOver()
    {
        Debug.Log("GameOver() chamado!");
        SaveScore();
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over Panel ativado com sucesso!");
        }
        else
        {
            Debug.LogError("Game Over Panel está NULL! Configure no Inspector do GameController.");
        }
        
        Time.timeScale = 0f;
        Debug.Log("Time.timeScale = 0");
    }

    private void SaveScore()
    {
        RecordManager record = Object.FindFirstObjectByType<RecordManager>();
        if (record != null)
        {
            record.CheckNewRecord();
            Debug.Log("Pontuação salva!");
        }
    }

    public void RestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitButton()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}