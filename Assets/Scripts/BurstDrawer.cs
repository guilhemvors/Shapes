using UnityEngine;
using UnityEngine.UI;

public class BurstDrawer
{
	public void Draw(VertexHelper vertexHelper, FlyingRectangle rectangle, AnimationCurve scaleOverLifetime)
	{
		float progress = (Time.time - rectangle.startTime) / rectangle.durationSeconds;
		if (progress < 0f || progress >= 1f)
		{
			return;
		}

		float length = rectangle.length * scaleOverLifetime.Evaluate(progress);
		float innerDistance = rectangle.startDistance + rectangle.travelDistance * SlowDown(progress);
		PolygonShape shape = new PolygonShape();
		shape.outline = PolygonOutlines.Rectangle;
		shape.center = new Vector2(rectangle.side * (innerDistance + length / 2f), rectangle.height);
		// A dash keeps its thickness until it is as short as it is thick.
		shape.size = new Vector2(length, Mathf.Min(rectangle.thickness, length));
		shape.angleDegrees = rectangle.side * rectangle.spinDegrees * progress;
		shape.color = rectangle.color;
		PolygonMesh.Add(vertexHelper, shape);
	}

	private float SlowDown(float progress)
	{
		return 1f - Mathf.Pow(1f - progress, 3f);
	}
}
