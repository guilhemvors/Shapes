using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfettiGraphic : EffectGraphic
{
	public ConfettiSettings settings = null;

	private List<ConfettiPiece> pieces = new List<ConfettiPiece>();

	protected override float DurationSeconds
	{
		get { return (settings.burstCount - 1) * settings.burstIntervalSeconds + settings.maximumLifetimeSeconds; }
	}

	public void Play(ConfettiBuilder confettiBuilder, List<Color> colors)
	{
		Rect area = rectTransform.rect;
		float cannonHeight = area.center.y + settings.cannonHeightAboveCenter;
		pieces.Clear();
		for (int burstIndex = 0; burstIndex < settings.burstCount; burstIndex++)
		{
			ConfettiCannon cannon = new ConfettiCannon();
			cannon.startTime = Time.time + burstIndex * settings.burstIntervalSeconds;
			cannon.position = new Vector2(area.xMin, cannonHeight);
			cannon.direction = 1f;
			confettiBuilder.AddPieces(pieces, settings, colors, cannon);
			cannon.position = new Vector2(area.xMax, cannonHeight);
			cannon.direction = -1f;
			confettiBuilder.AddPieces(pieces, settings, colors, cannon);
		}

		Restart();
	}

	protected override void OnPopulateMesh(VertexHelper vertexHelper)
	{
		vertexHelper.Clear();
		foreach (ConfettiPiece piece in pieces)
		{
			DrawPiece(vertexHelper, piece);
		}
	}

	private void DrawPiece(VertexHelper vertexHelper, ConfettiPiece piece)
	{
		float elapsedSeconds = Time.time - piece.startTime;
		float progress = elapsedSeconds / piece.lifetimeSeconds;
		if (progress < 0f || progress >= 1f)
		{
			return;
		}

		float fallDistance = settings.gravity * elapsedSeconds * elapsedSeconds / 2f;
		float flutterRadians = 2f * Mathf.PI * piece.flutterTurnsPerSecond * elapsedSeconds;
		Vector2 flutterScale = new Vector2(Mathf.Abs(Mathf.Cos(flutterRadians)), 1f);
		PolygonShape shape = new PolygonShape();
		shape.outline = piece.outline;
		shape.center = piece.startPosition + piece.velocity * elapsedSeconds + Vector2.down * fallDistance;
		shape.size = Vector2.Scale(piece.size, flutterScale) * settings.scaleOverLifetime.Evaluate(progress);
		shape.angleDegrees = piece.startAngleDegrees + piece.spinDegreesPerSecond * elapsedSeconds;
		shape.color = piece.color;
		PolygonMesh.Add(vertexHelper, shape);
	}
}
