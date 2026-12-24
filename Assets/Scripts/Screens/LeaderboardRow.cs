using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
	public LeaderboardRowTexts texts = new LeaderboardRowTexts();
	public GameObject highlight = null;

	public void Show(Ranking ranking, int rankingIndex)
	{
		bool hasEntry = rankingIndex < ranking.entries.Count;
		gameObject.SetActive(hasEntry);
		highlight.SetActive(rankingIndex == ranking.roundIndex);
		if (hasEntry)
		{
			int rank = rankingIndex + 1;
			LeaderboardEntry entry = ranking.entries[rankingIndex];
			texts.rankText.text = rank.ToString();
			texts.nameText.text = entry.playerName;
			texts.scoreText.text = entry.score.ToString();
		}
	}
}
