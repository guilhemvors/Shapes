[System.Serializable]
public class Celebration
{
	public SunburstGraphic sunburst = null;
	public ParticleEffect confetti = new ParticleEffect();

	public void Show(PaletteData colorPalette)
	{
		sunburst.Play(colorPalette.GetColors());
		confetti.Show(colorPalette);
	}

	public void Clear()
	{
		sunburst.Clear();
		confetti.Clear();
	}
}
