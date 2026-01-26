using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class LeaderboardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Transform entriesContainer;
    [SerializeField] private GameObject entryPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private List<GameObject> entryObjects = new List<GameObject>();

    private void Start()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }
    }

    public void ShowLeaderboard()
    {
        ShowLeaderboard(true);
    }

    public void ShowLeaderboard(bool pauseGame)
    {
        Debug.Log("[LeaderboardUI] ShowLeaderboard chamado");
        
        if (LeaderboardManager.Instance == null)
        {
            Debug.LogError("[LeaderboardUI] ❌ LeaderboardManager não encontrado!");
            return;
        }

        Debug.Log("[LeaderboardUI] LeaderboardManager encontrado. Limpando entradas antigas...");
        ClearEntries();
        
        Debug.Log("[LeaderboardUI] Populando leaderboard...");
        PopulateLeaderboard();

        if (leaderboardPanel != null)
        {
            Debug.Log("[LeaderboardUI] Ativando painel...");
            leaderboardPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("[LeaderboardUI] ❌ leaderboardPanel é null!");
        }

        if (pauseGame)
        {
            Debug.Log("[LeaderboardUI] Pausando jogo (Time.timeScale = 0)");
            Time.timeScale = 0f;
        }
    }

    public void HideLeaderboard()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void PopulateLeaderboard()
    {
        LeaderboardData data = LeaderboardManager.Instance.GetLeaderboard();
        
        Debug.Log($"[LeaderboardUI] Populando leaderboard com {data.entries.Count} entradas");
        
        if (data.entries.Count == 0)
        {
            if (titleText != null)
            {
                titleText.text = "RANKING - Nenhum registro ainda";
            }
            Debug.LogWarning("[LeaderboardUI] Nenhuma entrada no leaderboard!");
            return;
        }

        if (titleText != null)
        {
            titleText.text = "🏆 TOP 10 MELHORES 🏆";
        }

        for (int i = 0; i < data.entries.Count; i++)
        {
            Debug.Log($"[LeaderboardUI] Criando entrada {i + 1}: {data.entries[i].playerName} - {data.entries[i].score:F1} KG");
            CreateEntryUI(i + 1, data.entries[i]);
        }
    }

    private void CreateEntryUI(int rank, LeaderboardEntry entry)
    {
        GameObject entryObj;

        if (entryPrefab != null)
        {
            entryObj = Instantiate(entryPrefab, entriesContainer);
        }
        else
        {
            entryObj = new GameObject($"Entry_{rank}");
            entryObj.transform.SetParent(entriesContainer, false);
            
            RectTransform rectTransform = entryObj.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(500, 40);
            
            TextMeshProUGUI text = entryObj.AddComponent<TextMeshProUGUI>();
            text.fontSize = 24;
            text.alignment = TextAlignmentOptions.Left;
            text.color = Color.white;
        }

        TextMeshProUGUI entryText = entryObj.GetComponent<TextMeshProUGUI>();
        
        if (entryText != null)
        {
            string rankText = $"{rank}º";
            string nameText = entry.playerName;
            string scoreText = $"{entry.score:F1} KG";
            
            entryText.text = $"{rankText,-6}{nameText,-20}{scoreText}";

            if (rank == 1)
            {
                entryText.color = new Color(1f, 0.84f, 0f);
                entryText.fontStyle = FontStyles.Bold;
            }
            else if (rank == 2)
            {
                entryText.color = new Color(0.75f, 0.75f, 0.75f);
            }
            else if (rank == 3)
            {
                entryText.color = new Color(0.8f, 0.5f, 0.2f);
            }
            
            Debug.Log($"[LeaderboardUI] Entrada criada: {entryText.text}");
        }

        entryObjects.Add(entryObj);
    }

    private void ClearEntries()
    {
        foreach (GameObject obj in entryObjects)
        {
            Destroy(obj);
        }
        entryObjects.Clear();
    }
}
