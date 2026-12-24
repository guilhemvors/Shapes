using UnityEngine;

public class ShakeAnimation : CurveAnimation
{
	// Rotates instead of moving because the grid layout controls the position of the tiles.
	protected override void ApplyValue(float value)
	{
		transform.localRotation = Quaternion.Euler(0f, 0f, value);
	}
}
