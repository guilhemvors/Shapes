using UnityEngine;

// The gauge must rest at the horizontal position 0, where the curve starts and ends.
public class PenaltyAnimation : CurveAnimation
{
	public float flashSeconds = 0f;

	public bool IsFlashing { get { return enabled && ElapsedSeconds < flashSeconds; } }

	protected override void ApplyValue(float value)
	{
		RectTransform rectTransform = transform as RectTransform;
		rectTransform.anchoredPosition = new Vector2(value, rectTransform.anchoredPosition.y);
	}
}
