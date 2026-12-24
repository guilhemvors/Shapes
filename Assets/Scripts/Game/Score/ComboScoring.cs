[System.Serializable]
public class ComboScoring
{
	public Score score = new Score();
	public Combo combo = new Combo();
	public ParticleEffect comboEffect = new ParticleEffect();

	public void Begin()
	{
		score.Begin();
		combo.Begin();
		comboEffect.Clear();
	}

	public void RewardTap(int pointsPerTile, ColorPalette colorPalette)
	{
		bool isTapCelebrated = combo.Increase();
		score.Increase(pointsPerTile * combo.Stage);
		if (isTapCelebrated)
		{
			comboEffect.Show(colorPalette);
		}
	}
}
