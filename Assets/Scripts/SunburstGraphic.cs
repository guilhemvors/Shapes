using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SunburstGraphic : EffectGraphic
{
	public SunburstSettings settings = null;

	private List<Color> rayColors = new List<Color>();

	protected override float DurationSeconds
	{
		get
		{
			AnimationCurve growth = settings.growthOverSeconds;
			return growth[growth.length - 1].time;
		}
	}

	public void Play(List<Color> colors)
	{
		rayColors = colors;
		Restart();
	}

	protected override void OnPopulateMesh(VertexHelper vertexHelper)
	{
		const float DegreesPerTurn = 360f;
		vertexHelper.Clear();
		float growth = settings.growthOverSeconds.Evaluate(ElapsedSeconds);
		float outerRadius = settings.startRadius + settings.rayLength;
		float rayWidth = 2f * outerRadius * Mathf.Tan(settings.rayAngleDegrees * Mathf.Deg2Rad / 2f);
		PolygonShape ray = new PolygonShape();
		ray.outline = PolygonOutlines.Ray;
		ray.size = new Vector2(settings.rayLength, rayWidth) * growth;
		for (int rayIndex = 0; rayIndex < settings.rayCount; rayIndex++)
		{
			ray.angleDegrees = DegreesPerTurn * rayIndex / settings.rayCount + settings.turnDegreesPerSecond * ElapsedSeconds;
			float radians = ray.angleDegrees * Mathf.Deg2Rad;
			ray.center = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * settings.startRadius;
			ray.color = rayColors[rayIndex % rayColors.Count];
			PolygonMesh.Add(vertexHelper, ray);
		}
	}
}
