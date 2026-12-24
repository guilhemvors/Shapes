[System.Serializable]
public class ComboScoring
{
	public Score score = new Score();
	public Combo combo = new Combo();
	public TapReward tapReward = new TapReward();

	public void Begin()
	{
		score.Begin();
		combo.Begin();
		tapReward.Begin();
	}

	public void RewardTap(int pointsPerTile, PaletteData colorPalette)
	{
		tapReward.litTapSound.Play(combo.ChainedTaps);
		bool isTapCelebrated = combo.Increase();
		score.Increase(pointsPerTile * combo.Stage);
		if (isTapCelebrated)
		{
			tapReward.comboEffect.Show(colorPalette);
		}
	}
}
