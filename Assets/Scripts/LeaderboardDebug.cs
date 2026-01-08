using UnityEngine;

public class LeaderboardDebug : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            TestAddScores();
        }
        
        if (Input.GetKeyDown(KeyCode.Y))
        {
            ShowLeaderboardData();
        }
        
        if (Input.GetKeyDown(KeyCode.R) && Input.GetKey(KeyCode.LeftShift))
        {
            ClearLeaderboard();
        }
    }
    
    void TestAddScores()
    {
        if (LeaderboardManager.Instance == null)
        {
            Debug.LogError("[DEBUG] LeaderboardManager não encontrado!");
            return;
        }
        
        Debug.Log("[DEBUG] ===== ADICIONANDO PONTUAÇÕES DE TESTE =====");
        LeaderboardManager.Instance.AddScore("TESTE1", 100f);
        LeaderboardManager.Instance.AddScore("TESTE2", 85.5f);
        LeaderboardManager.Instance.AddScore("TESTE3", 72.3f);
        Debug.Log("[DEBUG] ===== 3 PONTUAÇÕES ADICIONADAS =====");
    }
    
    void ShowLeaderboardData()
    {
        if (LeaderboardManager.Instance == null)
        {
            Debug.LogError("[DEBUG] LeaderboardManager não encontrado!");
            return;
        }
        
        Debug.Log("[DEBUG] ===== DADOS DO LEADERBOARD =====");
        LeaderboardData data = LeaderboardManager.Instance.GetLeaderboard();
        Debug.Log($"[DEBUG] Total de entradas: {data.entries.Count}");
        
        for (int i = 0; i < data.entries.Count; i++)
        {
            Debug.Log($"[DEBUG] {i + 1}º - {data.entries[i].playerName} - {data.entries[i].score:F1} KG - {data.entries[i].date}");
        }
        Debug.Log("[DEBUG] ===================================");
    }
    
    void ClearLeaderboard()
    {
        if (LeaderboardManager.Instance == null)
        {
            Debug.LogError("[DEBUG] LeaderboardManager não encontrado!");
            return;
        }
        
        Debug.Log("[DEBUG] ===== LIMPANDO LEADERBOARD =====");
        LeaderboardManager.Instance.ClearLeaderboard();
        Debug.Log("[DEBUG] ===== LEADERBOARD LIMPO =====");
    }
}
