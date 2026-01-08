using System;

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public float score;
    public string date;

    public LeaderboardEntry(string name, float score)
    {
        this.playerName = name;
        this.score = score;
        this.date = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
    }
}
