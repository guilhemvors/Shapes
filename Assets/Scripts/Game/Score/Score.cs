using TMPro;

[System.Serializable]
public class Score
{
	public TextMeshProUGUI scoreText = null;
	public BestScore bestScore = new BestScore();

	public int CurrentScore { get; private set; } = 0;

	public void Begin()
	{
		CurrentScore = 0;
		bestScore.RememberPreviousScore();
		Show();
	}

	public void Increase(int points)
	{
		CurrentScore += points;
		bestScore.Submit(CurrentScore);
		Show();
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void ResetBestScore()
	{
		bestScore.Reset();
		Show();
	}
#endif

	private void Show()
	{
		scoreText.text = EqualWidthDigits.Format(CurrentScore.ToString());
		bestScore.Show();
	}
}
