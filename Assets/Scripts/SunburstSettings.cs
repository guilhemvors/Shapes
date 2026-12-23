using UnityEngine;

// All sizes and distances are in canvas units, where the screen is 1080 units wide.
[CreateAssetMenu(fileName = "SunburstSettings", menuName = "Shapes/Sunburst Settings")]
public class SunburstSettings : ScriptableObject
{
	public int rayCount = 0;
	public float startRadius = 0f;
	public float rayLength = 0f;
	public float rayAngleDegrees = 0f;
	public float turnDegreesPerSecond = 0f;
	// The last key sets the duration of the effect.
	public AnimationCurve growthOverSeconds = new AnimationCurve();
}
