using UnityEngine;

public class EndScreen : MonoBehaviour
{
	public ScorePanel newHighScorePanel = null;
	public ScorePanel highScoreKeptPanel = null;
	public Celebration celebration = new Celebration();

	public void Show(Score score, ColorPalette colorPalette)
	{
		int roundScore = score.CurrentScore;
		int previousHighScore = score.bestScore.PreviousScore;
		gameObject.SetActive(true);
		if (roundScore > previousHighScore)
		{
			newHighScorePanel.Show(roundScore, previousHighScore);
			celebration.Show(colorPalette);
		}
		else
		{
			highScoreKeptPanel.Show(previousHighScore, roundScore);
		}
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void ShowResetHighScore()
	{
		newHighScorePanel.ShowHighScore(0);
		highScoreKeptPanel.ShowHighScore(0);
	}
#endif

	public void Hide()
	{
		celebration.Clear();
		newHighScorePanel.Hide();
		highScoreKeptPanel.Hide();
		gameObject.SetActive(false);
	}
}
