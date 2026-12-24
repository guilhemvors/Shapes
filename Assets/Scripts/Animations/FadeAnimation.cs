using TMPro;

public class FadeAnimation : CurveAnimation
{
	public TextMeshProUGUI text = null;

	protected override void ApplyValue(float value)
	{
		text.alpha = value;
	}
}
