using UnityEngine;

public struct ConfettiPiece
{
	public Vector2[] outline;
	public Vector2 startPosition;
	public Vector2 velocity;
	public Vector2 size;
	public float startTime;
	public float lifetimeSeconds;
	public float startAngleDegrees;
	public float spinDegreesPerSecond;
	public float flutterTurnsPerSecond;
	public Color color;
}
