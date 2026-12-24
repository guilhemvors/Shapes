[System.Serializable]
public class Celebration
{
	public SunburstGraphic sunburst = null;
	public ParticleEffect confetti = new ParticleEffect();
	public ParticleEffect fallingConfetti = new ParticleEffect();

	public void Show(PaletteData colorPalette)
	{
		sunburst.Play(colorPalette.GetColors());
		confetti.Show(colorPalette);
		fallingConfetti.Show(colorPalette);
	}

	public void Clear()
	{
		sunburst.Clear();
		confetti.Clear();
		fallingConfetti.Clear();
	}
}
