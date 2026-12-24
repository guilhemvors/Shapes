using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class ComboText
{
	public TextMeshProUGUI text = null;
	public PopAnimation upgradeAnimation = null;
	public List<CurveAnimation> failAnimations = new List<CurveAnimation>();

	public void Hide()
	{
		text.text = string.Empty;
	}

	public void ShowUpgrade(int stage)
	{
		foreach (CurveAnimation failAnimation in failAnimations)
		{
			failAnimation.Rewind();
		}

		text.text = "Combo x" + stage;
		upgradeAnimation.Play();
	}

	public void ShowFail()
	{
		foreach (CurveAnimation failAnimation in failAnimations)
		{
			failAnimation.Play();
		}
	}
}
