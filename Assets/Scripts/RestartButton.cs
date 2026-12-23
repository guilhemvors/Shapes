using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RestartButton : MonoBehaviour
{
	public Image image = null;
	public TextMeshProUGUI label = null;

	public void ApplyPalette(ColorPalette colorPalette)
	{
		image.color = colorPalette.RestartButtonColor;
		label.color = colorPalette.restartLabelColor;
	}
}
