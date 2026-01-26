using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    private const string LEADERBOARD_KEY = "LeaderboardData";
    private LeaderboardData leaderboardData;

    public static LeaderboardManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadLeaderboard();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadLeaderboard()
    {
        string jsonData = PlayerPrefs.GetString(LEADERBOARD_KEY, "");
        
        Debug.Log($"[LeaderboardManager] Carregando leaderboard. JSON: '{jsonData}'");
        
        if (string.IsNullOrEmpty(jsonData))
        {
            leaderboardData = new LeaderboardData();
            Debug.Log("[LeaderboardManager] Novo leaderboard criado (vazio)");
        }
        else
        {
            leaderboardData = JsonUtility.FromJson<LeaderboardData>(jsonData);
            Debug.Log($"[LeaderboardManager] Leaderboard carregado com {leaderboardData.entries.Count} entradas");
            
            for (int i = 0; i < leaderboardData.entries.Count; i++)
            {
                Debug.Log($"[LeaderboardManager] Entrada {i + 1}: {leaderboardData.entries[i].playerName} - {leaderboardData.entries[i].score:F1} KG");
            }
        }
    }

    public void SaveLeaderboard()
    {
        string jsonData = JsonUtility.ToJson(leaderboardData);
        PlayerPrefs.SetString(LEADERBOARD_KEY, jsonData);
        PlayerPrefs.Save();
        Debug.Log($"[LeaderboardManager] Leaderboard salvo. JSON: {jsonData}");
        Debug.Log($"[LeaderboardManager] Total de entradas: {leaderboardData.entries.Count}");
    }

    public void AddScore(string playerName, float score)
    {
        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Jogador";
        }

        Debug.Log($"[LeaderboardManager] AddScore chamado: {playerName} - {score:F1} KG");
        
        LeaderboardEntry newEntry = new LeaderboardEntry(playerName, score);
        Debug.Log($"[LeaderboardManager] Nova entrada criada: {newEntry.playerName} - {newEntry.score:F1} KG - {newEntry.date}");
        
        leaderboardData.AddEntry(newEntry);
        Debug.Log($"[LeaderboardManager] Entrada adicionada. Total agora: {leaderboardData.entries.Count}");
        
        SaveLeaderboard();
        
        Debug.Log($"[LeaderboardManager] ✅ Nova pontuação adicionada: {playerName} - {score:F1} KG");
    }

    public LeaderboardData GetLeaderboard()
    {
        Debug.Log($"[LeaderboardManager] GetLeaderboard chamado. Entradas: {leaderboardData.entries.Count}");
        return leaderboardData;
    }

    public bool IsTopScore(float score)
    {
        if (leaderboardData.entries.Count < 10)
        {
            return true;
        }

        return score > leaderboardData.entries[leaderboardData.entries.Count - 1].score;
    }

    public int GetRank(float score)
    {
        for (int i = 0; i < leaderboardData.entries.Count; i++)
        {
            if (score > leaderboardData.entries[i].score)
            {
                return i + 1;
            }
        }
        
        return leaderboardData.entries.Count + 1;
    }

    public void ClearLeaderboard()
    {
        leaderboardData = new LeaderboardData();
        SaveLeaderboard();
        Debug.Log("Leaderboard resetado");
    }
}
