[System.Serializable]
public class Round
{
	public RoundSettings settings = null;
	public RoundTimer timer = new RoundTimer();
	public Score score = new Score();

	public bool IsOver { get { return timer.IsOver; } }

	public void Begin()
	{
		timer.Begin(settings.roundSeconds);
		score.Begin();
	}

	public void ShowRemainingTime()
	{
		timer.Show();
	}

	public void RewardTap()
	{
		score.Increase(settings.pointsPerTile);
	}

	public void PenalizeTap()
	{
		timer.RemoveSeconds(settings.wrongTapPenaltySeconds);
	}
}
