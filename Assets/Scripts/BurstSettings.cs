using UnityEngine;

// All sizes and distances are in canvas units, where the screen is 1080 units wide.
[CreateAssetMenu(fileName = "BurstSettings", menuName = "Shapes/Burst Settings")]
public class BurstSettings : ScriptableObject
{
	// Measured from the center, on both sides.
	public float startDistance = 0f;
	public DashesSettings dashes = new DashesSettings();
	public FlyingSquaresSettings squares = new FlyingSquaresSettings();
	public AnimationCurve scaleOverLifetime = new AnimationCurve();
}
