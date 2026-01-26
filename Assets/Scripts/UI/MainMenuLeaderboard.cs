using UnityEngine;
using TMPro;

public class MainMenuLeaderboard : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform entriesContainer;
    [SerializeField] private GameObject entryPrefab;
    [SerializeField] private TextMeshProUGUI titleText;

    private void OnEnable()
    {
        PopulateLeaderboard();
    }

    private void PopulateLeaderboard()
    {
        ClearEntries();

        LeaderboardManager leaderboardManager = LeaderboardManager.Instance;
        if (leaderboardManager == null)
        {
            Debug.LogWarning("[MainMenuLeaderboard] LeaderboardManager não encontrado!");
            return;
        }

        var leaderboardData = leaderboardManager.GetLeaderboard();
        if (leaderboardData == null || leaderboardData.entries == null)
        {
            Debug.LogWarning("[MainMenuLeaderboard] Leaderboard vazio!");
            return;
        }

        var entries = leaderboardData.entries;
        int maxEntries = Mathf.Min(entries.Count, 10);

        if (titleText != null)
        {
            titleText.text = $"RANKING - TOP {maxEntries}";
        }

        for (int i = 0; i < maxEntries; i++)
        {
            if (entryPrefab != null && entriesContainer != null)
            {
                GameObject entryObj = Instantiate(entryPrefab, entriesContainer);
                
                TextMeshProUGUI[] texts = entryObj.GetComponentsInChildren<TextMeshProUGUI>();
                if (texts.Length >= 3)
                {
                    texts[0].text = $"{i + 1}º";
                    texts[1].text = entries[i].playerName;
                    texts[2].text = $"{entries[i].score:F0} KG";
                }
            }
        }
    }

    private void ClearEntries()
    {
        if (entriesContainer != null)
        {
            foreach (Transform child in entriesContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
