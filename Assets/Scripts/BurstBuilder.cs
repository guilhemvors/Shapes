using System.Collections.Generic;
using UnityEngine;

public class BurstBuilder
{
	public void AddDashes(List<FlyingRectangle> rectangles, DashesSettings settings, List<Color> colors, float startDistance)
	{
		const int SideCount = 2;
		float centerRow = (settings.rowCount - 1) / 2f;
		for (int dashIndex = 0; dashIndex < settings.rowCount * SideCount; dashIndex++)
		{
			int rowIndex = dashIndex / SideCount;
			FlyingRectangle dash = new FlyingRectangle();
			dash.startTime = Time.time + rowIndex * settings.rowDelaySeconds;
			dash.durationSeconds = settings.durationSeconds;
			dash.side = GetSide(dashIndex);
			dash.height = (centerRow - rowIndex) * settings.rowSpacing;
			dash.startDistance = startDistance;
			dash.travelDistance = settings.travelDistance;
			dash.length = settings.length;
			dash.thickness = settings.thickness;
			dash.color = colors[rowIndex % colors.Count];
			rectangles.Add(dash);
		}
	}

	public void AddSquares(List<FlyingRectangle> rectangles, FlyingSquaresSettings settings, List<Color> colors, float startDistance)
	{
		for (int squareIndex = 0; squareIndex < settings.count; squareIndex++)
		{
			FlyingRectangle square = new FlyingRectangle();
			square.startTime = Time.time + Random.Range(0f, settings.maximumDelaySeconds);
			square.durationSeconds = Random.Range(settings.minimumDurationSeconds, settings.maximumDurationSeconds);
			square.side = GetSide(squareIndex);
			square.height = Random.Range(-settings.maximumHeightOffset, settings.maximumHeightOffset);
			square.startDistance = startDistance;
			square.travelDistance = Random.Range(settings.minimumTravelDistance, settings.maximumTravelDistance);
			square.length = Random.Range(settings.minimumSize, settings.maximumSize);
			square.thickness = square.length;
			square.spinDegrees = settings.spinDegrees;
			square.color = colors[squareIndex % colors.Count];
			rectangles.Add(square);
		}
	}

	private float GetSide(int index)
	{
		return index % 2 == 0 ? -1f : 1f;
	}
}
