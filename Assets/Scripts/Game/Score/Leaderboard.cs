using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class Leaderboard
{
	private const string StorageKey = "Leaderboard";

	// In the order of the rounds, so the last entry is always the latest round.
	[SerializeField] private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
	[SerializeField] private string lastPlayerName = string.Empty;

	public string LastPlayerName { get { return lastPlayerName; } }

	public void Load()
	{
		string json = PlayerPrefs.GetString(StorageKey, "{}");
		JsonUtility.FromJsonOverwrite(json, this);
	}

	public void Add(string playerName, int score)
	{
		LeaderboardEntry entry = new LeaderboardEntry();
		entry.score = score;
		entries.Add(entry);
		RenameLatest(playerName);
	}

	public void RenameLatest(string playerName)
	{
		lastPlayerName = playerName;
		// The debug panel can empty the board while the name field is still shown.
		if (entries.Count > 0)
		{
			entries[entries.Count - 1].playerName = playerName;
		}

		Save();
	}

	public Ranking RankLatest()
	{
		// OrderByDescending keeps the order of equal scores, so the older entry stays above.
		IOrderedEnumerable<LeaderboardEntry> orderedEntries = entries.OrderByDescending(entry => entry.score);
		LeaderboardEntry latestEntry = entries.LastOrDefault();
		Ranking ranking = new Ranking();
		ranking.entries = orderedEntries.ToList();
		ranking.roundIndex = ranking.entries.IndexOf(latestEntry);
		return ranking;
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void Reset()
	{
		// The board may not be loaded yet, and saving it would then erase the last name.
		Load();
		entries.Clear();
		Save();
	}
#endif

	private void Save()
	{
		string json = JsonUtility.ToJson(this);
		PlayerPrefs.SetString(StorageKey, json);
		PlayerPrefs.Save();
	}
}
