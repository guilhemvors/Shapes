using UnityEngine;

public static class PolygonOutlines
{
	public static readonly Vector2[] Rectangle = { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0.5f, 0.5f), new Vector2(-0.5f, 0.5f) };
	public static readonly Vector2[] Ray = { new Vector2(0f, 0f), new Vector2(1f, -0.5f), new Vector2(1f, 0.5f) };
	public static readonly Vector2[] Triangle = CreateRadial(3, 0.5f);
	public static readonly Vector2[] Circle = CreateRadial(20, 0.5f);
	public static readonly Vector2[] Star = CreateRadial(10, 0.24f);

	// Every second corner is at the given radius, and the others are at 0.5.
	private static Vector2[] CreateRadial(int cornerCount, float alternateRadius)
	{
		Vector2[] outline = new Vector2[cornerCount];
		for (int cornerIndex = 0; cornerIndex < cornerCount; cornerIndex++)
		{
			float radius = cornerIndex % 2 == 0 ? 0.5f : alternateRadius;
			float radians = 2f * Mathf.PI * cornerIndex / cornerCount;
			outline[cornerIndex] = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
		}

		return outline;
	}
}
