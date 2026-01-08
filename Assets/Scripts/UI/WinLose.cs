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
        
        // Usa gameOverPanel se winPanel não estiver configurado
        GameObject panelToActivate = winPanel != null ? winPanel : gameOverPanel;
        
        if (panelToActivate != null)
        {
            panelToActivate.SetActive(true);
        }
    }

    public void Lose()
    {
        Debug.Log("[WinLose] Lose() iniciado");
        Debug.Log("[WinLose] Chamando SaveScore()");
        SaveScore();
        Debug.Log("[WinLose] SaveScore() concluído");
        
        Debug.Log("[WinLose] Definindo Time.timeScale = 0f");
        Time.timeScale = 0f;
        Debug.Log("[WinLose] Time.timeScale definido");
        
        // Usa gameOverPanel se losePanel não estiver configurado
        GameObject panelToActivate = losePanel != null ? losePanel : gameOverPanel;
        
        if (panelToActivate != null)
        {
            Debug.Log($"[WinLose] Ativando painel: {panelToActivate.name}");
            panelToActivate.SetActive(true);
            Debug.Log("[WinLose] Painel ativado com sucesso!");
        }
        else
        {
            Debug.LogError("[WinLose] Nenhum painel configurado! Configure losePanel ou gameOverPanel no Inspector.");
        }
        
        Debug.Log("[WinLose] Lose() finalizado");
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
        Debug.Log("[WinLose] SaveScore() iniciado");
        Debug.Log("[WinLose] Buscando RecordManager...");
        RecordManager record = Object.FindFirstObjectByType<RecordManager>();
        
        if (record != null)
        {
            Debug.Log("[WinLose] RecordManager encontrado, chamando CheckNewRecord()");
            record.CheckNewRecord();
            Debug.Log("Pontuação salva!");
        }
        else
        {
            Debug.LogWarning("[WinLose] RecordManager não encontrado!");
        }
        
        Debug.Log("[WinLose] SaveScore() finalizado");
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