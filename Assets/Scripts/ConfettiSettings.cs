using UnityEngine;

// All sizes, distances and speeds are in canvas units, where the screen is 1080 units wide.
[CreateAssetMenu(fileName = "ConfettiSettings", menuName = "Shapes/Confetti Settings")]
public class ConfettiSettings : ScriptableObject
{
	public int burstCount = 0;
	public float burstIntervalSeconds = 0f;
	public int piecesPerCannon = 0;
	public float cannonHeightAboveCenter = 0f;
	public float minimumInwardSpeed = 0f;
	public float maximumInwardSpeed = 0f;
	public float minimumUpwardSpeed = 0f;
	public float maximumUpwardSpeed = 0f;
	public float gravity = 0f;
	public float minimumSize = 0f;
	public float maximumSize = 0f;
	public float barThicknessRatio = 0f;
	public float maximumSpinDegreesPerSecond = 0f;
	public float barFlutterTurnsPerSecond = 0f;
	public float minimumLifetimeSeconds = 0f;
	public float maximumLifetimeSeconds = 0f;
	public AnimationCurve scaleOverLifetime = new AnimationCurve();
}
