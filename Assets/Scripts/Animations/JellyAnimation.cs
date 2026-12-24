using UnityEngine;

// The inherited curve sets the width and the duration.
public class JellyAnimation : CurveAnimation
{
	public AnimationCurve heightOverSeconds = new AnimationCurve();

	protected override void ApplyAt(float seconds)
	{
		base.ApplyAt(seconds);
		float height = heightOverSeconds.Evaluate(seconds);
		transform.localScale = new Vector3(transform.localScale.x, height, 1f);
	}

	protected override void ApplyValue(float value)
	{
		transform.localScale = new Vector3(value, transform.localScale.y, 1f);
	}
}
