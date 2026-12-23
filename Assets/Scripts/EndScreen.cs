using UnityEngine;

public class EndScreen : MonoBehaviour
{
	public ScorePanel newHighScorePanel = null;
	public ScorePanel highScoreKeptPanel = null;
	public RestartButton restartButton = null;

	public void Show(Score score)
	{
		int roundScore = score.CurrentScore;
		int previousHighScore = score.bestScore.PreviousScore;
		gameObject.SetActive(true);
		if (roundScore > previousHighScore)
		{
			newHighScorePanel.Show(roundScore, previousHighScore);
		}
		else
		{
			highScoreKeptPanel.Show(previousHighScore, roundScore);
		}
	}

	public void ApplyPalette(ColorPalette colorPalette)
	{
		restartButton.ApplyPalette(colorPalette);
	}

	public void Hide()
	{
		newHighScorePanel.Hide();
		highScoreKeptPanel.Hide();
		gameObject.SetActive(false);
	}
}
