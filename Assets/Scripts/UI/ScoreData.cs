using UnityEngine;
using System.Collections.Generic; // <--- ESTA LINHA RESOLVE O ERRO

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public float score;
}

[System.Serializable]
public class LeaderboardData
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}