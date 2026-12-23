using System.Collections.Generic;
using UnityEngine;

public class ConfettiBuilder
{
	private List<Vector2[]> smallShapes = new List<Vector2[]> { PolygonOutlines.Circle, PolygonOutlines.Triangle, PolygonOutlines.Rectangle, PolygonOutlines.Star };

	public void AddPieces(List<ConfettiPiece> pieces, ConfettiSettings settings, List<Color> colors, ConfettiCannon cannon)
	{
		// One piece in three is a small shape, and the others are bars.
		const int SmallShapeInterval = 3;
		for (int pieceIndex = 0; pieceIndex < settings.piecesPerCannon; pieceIndex++)
		{
			bool isBar = pieceIndex % SmallShapeInterval != 0;
			float inwardSpeed = Random.Range(settings.minimumInwardSpeed, settings.maximumInwardSpeed);
			float upwardSpeed = Random.Range(settings.minimumUpwardSpeed, settings.maximumUpwardSpeed);
			float length = Random.Range(settings.minimumSize, settings.maximumSize);
			ConfettiPiece piece = new ConfettiPiece();
			piece.outline = isBar ? PolygonOutlines.Rectangle : RandomPicker.Pick(smallShapes);
			piece.startPosition = cannon.position;
			piece.velocity = new Vector2(cannon.direction * inwardSpeed, upwardSpeed);
			piece.size = new Vector2(length, isBar ? length * settings.barThicknessRatio : length);
			piece.startTime = cannon.startTime;
			piece.lifetimeSeconds = Random.Range(settings.minimumLifetimeSeconds, settings.maximumLifetimeSeconds);
			piece.startAngleDegrees = Random.Range(0f, 360f);
			piece.spinDegreesPerSecond = Random.Range(-settings.maximumSpinDegreesPerSecond, settings.maximumSpinDegreesPerSecond);
			piece.flutterTurnsPerSecond = isBar ? settings.barFlutterTurnsPerSecond : 0f;
			piece.color = RandomPicker.Pick(colors);
			pieces.Add(piece);
		}
	}
}
