[System.Serializable]
public class Celebration
{
	public SunburstGraphic sunburst = null;
	public ConfettiGraphic confetti = null;

	private ConfettiBuilder confettiBuilder = new ConfettiBuilder();

	public void Show(ColorPalette colorPalette)
	{
		sunburst.Play(colorPalette.litColors);
		confetti.Play(confettiBuilder, colorPalette.litColors);
	}

	public void Clear()
	{
		sunburst.Clear();
		confetti.Clear();
	}
}
