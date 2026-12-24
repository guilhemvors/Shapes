using UnityEngine;

public class EndScreen : MonoBehaviour
{
	public ScoreSummary scoreSummary = new ScoreSummary();
	public LeaderboardPanel leaderboardPanel = null;

	public void Show(Score score, PaletteData colorPalette)
	{
		gameObject.SetActive(true);
		scoreSummary.Show(score, colorPalette);
		leaderboardPanel.AddRound(score.CurrentScore);
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void ResetScores()
	{
		scoreSummary.ShowResetHighScore();
		leaderboardPanel.ResetScores();
	}
#endif

	public void Hide()
	{
		scoreSummary.Hide();
		gameObject.SetActive(false);
	}
}
