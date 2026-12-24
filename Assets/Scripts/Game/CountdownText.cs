using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class CountdownText
{
	public TextMeshProUGUI text = null;
	public List<CurveAnimation> animations = new List<CurveAnimation>();

	public void Show(CountdownStep step)
	{
		text.text = step.text;
		text.fontSize = step.fontSize;
		foreach (CurveAnimation animation in animations)
		{
			animation.PlayOver(step.durationSeconds);
		}
	}
}
