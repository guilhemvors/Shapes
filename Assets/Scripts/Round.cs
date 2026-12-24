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
		ShowRemainingTime();
		scoring.Begin();
	}

	public void ShowRemainingTime()
	{
		timer.Show(settings);
	}

	public void RewardTap(ColorPalette colorPalette)
	{
		scoring.RewardTap(settings.pointsPerTile, colorPalette);
	}

	public void PenalizeTap()
	{
		timer.ApplyPenalty(settings.wrongTapPenaltySeconds);
		BreakCombo();
	}

	public void BreakCombo()
	{
		scoring.combo.Break();
	}
}
