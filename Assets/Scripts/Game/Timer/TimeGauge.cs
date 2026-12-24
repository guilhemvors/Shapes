[System.Serializable]
public class TimeGauge
{
	public GaugeFill fill = new GaugeFill();
	public PulsingTimeText timeText = new PulsingTimeText();
	public PenaltyAnimation penaltyAnimation = null;

	public void Reset()
	{
		penaltyAnimation.Rewind();
	}

	public void ShowPenalty(float remainingSeconds)
	{
		timeText.ShowWithoutPulse(remainingSeconds);
		penaltyAnimation.Play();
	}

	public void Show(float remainingSeconds, RoundSettings settings)
	{
		float fillRatio = remainingSeconds / settings.roundSeconds;
		bool isTimeLow = remainingSeconds <= settings.lowTimeSeconds;
		fill.Show(fillRatio, isTimeLow || penaltyAnimation.IsFlashing);
		timeText.Show(remainingSeconds, isTimeLow);
	}
}
