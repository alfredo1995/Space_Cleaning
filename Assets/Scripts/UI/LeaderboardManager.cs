using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LeaderboardManager : MonoBehaviour
{
    private string saveKey = "LeaderboardSave";
    public int maxEntries = 5;

    public void AddScore(string name, float score)
    {
        LeaderboardData data = LoadScores();
        data.entries.Add(new ScoreEntry { playerName = name, score = score });

        // Ordena por maior pontuação e mantém apenas as melhores
        data.entries = data.entries.OrderByDescending(s => s.score).Take(maxEntries).ToList();

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }

    public LeaderboardData LoadScores()
    {
        string json = PlayerPrefs.GetString(saveKey, "");
        if (string.IsNullOrEmpty(json)) return new LeaderboardData();
        return JsonUtility.FromJson<LeaderboardData>(json);
    }
}