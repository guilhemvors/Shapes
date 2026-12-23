using UnityEngine;

// All sizes and distances are in canvas units, where the screen is 1080 units wide.
[CreateAssetMenu(fileName = "BurstSettings", menuName = "Shapes/Burst Settings")]
public class BurstSettings : ScriptableObject
{
	public DashesSettings dashes = new DashesSettings();
	public FlyingSquaresSettings squares = new FlyingSquaresSettings();
	public AnimationCurve scaleOverLifetime = new AnimationCurve();
}
