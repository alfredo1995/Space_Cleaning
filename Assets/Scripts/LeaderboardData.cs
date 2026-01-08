using System;
using System.Collections.Generic;

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

    public void AddEntry(LeaderboardEntry entry)
    {
        entries.Add(entry);
        SortEntries();
        
        if (entries.Count > 10)
        {
            entries.RemoveAt(entries.Count - 1);
        }
    }

    public void SortEntries()
    {
        entries.Sort((a, b) => b.score.CompareTo(a.score));
    }

    public List<LeaderboardEntry> GetTopEntries(int count)
    {
        int maxCount = count < entries.Count ? count : entries.Count;
        return entries.GetRange(0, maxCount);
    }
}
