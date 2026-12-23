[System.Serializable]
public class TimeGauge
{
	public GaugeFill fill = new GaugeFill();
	public PulsingTimeText timeText = new PulsingTimeText();

	public void Show(float remainingSeconds, RoundSettings settings)
	{
		float fillRatio = remainingSeconds / settings.roundSeconds;
		bool isTimeLow = remainingSeconds < settings.lowTimeSeconds;
		fill.Show(fillRatio, isTimeLow);
		timeText.Show(remainingSeconds);
	}
}
