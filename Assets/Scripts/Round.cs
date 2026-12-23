[System.Serializable]
public class Round
{
	public RoundSettings settings = null;
	public RoundTimer timer = new RoundTimer();
	public ComboScoring scoring = new ComboScoring();

	public bool IsOver { get { return timer.IsOver; } }

	public void Begin()
	{
		timer.Begin(settings.roundSeconds);
		scoring.Begin();
	}

	public void ShowRemainingTime()
	{
		timer.Show(settings);
	}

	public void RewardTap()
	{
		scoring.RewardTap(settings.pointsPerTile);
	}

	public void PenalizeTap()
	{
		timer.RemoveSeconds(settings.wrongTapPenaltySeconds);
		BreakCombo();
	}

	public void BreakCombo()
	{
		scoring.combo.Break();
	}
}
