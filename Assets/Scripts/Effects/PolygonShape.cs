using UnityEngine;

public struct PolygonShape
{
	// The corners turn counterclockwise, in a square of side 1 that is stretched to the size.
	public Vector2[] outline;
	public Vector2 center;
	public Vector2 size;
	public float angleDegrees;
	public Color color;
}
