using UnityEngine.UI;

[System.Serializable]
public class GaugeFill
{
	public Image image = null;
	public InterfaceColor normalColor = null;
	public InterfaceColor lowTimeColor = null;

	public void Show(float fillRatio, bool usesLowTimeColor)
	{
		InterfaceColor currentColor = usesLowTimeColor ? lowTimeColor : normalColor;
		image.fillAmount = fillRatio;
		image.color = currentColor.color;
	}
}
