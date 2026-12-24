[System.Serializable]
public class Celebration
{
	public SunburstGraphic sunburst = null;
	public ParticleEffect confetti = new ParticleEffect();

	public void Show(ColorPalette colorPalette)
	{
		sunburst.Play(colorPalette.litColors);
		confetti.Show(colorPalette);
	}

	public void Clear()
	{
		sunburst.Clear();
		confetti.Clear();
	}
}
