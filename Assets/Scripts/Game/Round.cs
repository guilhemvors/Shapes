[System.Serializable]
public class Round
{
	public RoundSettings settings = null;
	public RoundTimer timer = new RoundTimer();
	public ComboScoring scoring = new ComboScoring();

	public bool IsOver { get { return timer.IsOver; } }

	public void Prepare()
	{
		timer.ShowFullTime(settings);
		scoring.Begin();
	}

	public void Begin()
	{
		timer.Begin(settings.roundSeconds);
	}

	public void ShowRemainingTime()
	{
		timer.Show(settings);
	}

	public void RewardTap(PaletteData colorPalette)
	{
		scoring.RewardTap(settings.pointsPerTile, colorPalette);
	}

	public void PenalizeTap()
	{
		timer.ApplyPenalty(settings.wrongTapPenaltySeconds);
		scoring.PenalizeTap();
	}

	public void BreakCombo()
	{
		scoring.combo.Break();
	}
}
