using UnityEngine;

public class PopAnimation : CurveAnimation
{
	protected override void ApplyValue(float value)
	{
		transform.localScale = new Vector3(value, value, 1f);
	}
}
