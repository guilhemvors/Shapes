[System.Serializable]
public class ComboScoring
{
	public Score score = new Score();
	public Combo combo = new Combo();
	public TapEffects tapEffects = new TapEffects();

	public void Begin()
	{
		score.Begin();
		combo.Begin();
		tapEffects.Begin();
	}

	public void RewardTap(int pointsPerTile, PaletteData colorPalette)
	{
		tapEffects.sounds.PlayLitTap(combo.ChainedTaps);
		bool isTapCelebrated = combo.Increase();
		score.Increase(pointsPerTile * combo.Stage);
		if (isTapCelebrated)
		{
			tapEffects.comboEffect.Show(colorPalette);
		}
	}

	public void PenalizeTap()
	{
		tapEffects.sounds.PlayWrongTap();
		combo.Break();
	}
}
