[System.Serializable]
public class ComboEffect
{
	public BurstGraphic burstGraphic = null;

	private BurstBuilder burstBuilder = new BurstBuilder();

	public void Show(ColorPalette colorPalette)
	{
		burstGraphic.Play(burstBuilder, colorPalette.litColors);
	}

	public void Clear()
	{
		burstGraphic.Clear();
	}
}
