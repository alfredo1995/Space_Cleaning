using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class HighScoreEntry
{
    public string playerName;
    public float score;
}

public class LeaderboardDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI leaderboardText; // Arraste o objeto de texto da UI aqui no Inspector

    private const string SaveKey = "LeaderboardData";

    public void SaveScore(string name, float score)
    {
        List<HighScoreEntry> scores = LoadScores();
        scores.Add(new HighScoreEntry { playerName = name, score = score });

        // Ordena do maior para o menor e pega os 5 melhores
        var topScores = scores.OrderByDescending(s => s.score).Take(5).ToList();

        // Converte para JSON e salva
        string json = JsonUtility.ToJson(new SerializationWrapper<HighScoreEntry> { items = topScores });
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public List<HighScoreEntry> LoadScores()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        if (string.IsNullOrEmpty(json)) return new List<HighScoreEntry>();

        try
        {
            return JsonUtility.FromJson<SerializationWrapper<HighScoreEntry>>(json).items;
        }
        catch
        {
            return new List<HighScoreEntry>();
        }
    }

    public void UpdateDisplay()
    {
        // --- CORREÇÃO DE SEGURANÇA ---
        // Verifica se a referência foi atribuída no Inspector para evitar crash
        if (leaderboardText == null)
        {
            Debug.LogError($"<color=red>Erro no {gameObject.name}:</color> O campo 'Leaderboard Text' não foi arrastado no Inspector!");
            return; // Sai do método sem tentar acessar o texto nulo
        }

        List<HighScoreEntry> scores = LoadScores();

        // Limpa o texto e define o cabeçalho
        leaderboardText.text = "RANKING:\n";

        // Preenche com os dados salvos
        for (int i = 0; i < scores.Count; i++)
        {
            leaderboardText.text += $"{i + 1}. {scores[i].playerName} - {scores[i].score:F1} KG\n";
        }
    }

    // Classe auxiliar para permitir a serialização de listas pelo JsonUtility do Unity
    [System.Serializable]
    private class SerializationWrapper<T>
    {
        public List<T> items;
    }
}