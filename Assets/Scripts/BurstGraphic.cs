using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BurstGraphic : EffectGraphic
{
	public BurstSettings settings = null;

	// The capacity avoids memory allocations during a round.
	private List<FlyingRectangle> rectangles = new List<FlyingRectangle>(32);
	private BurstDrawer burstDrawer = new BurstDrawer();

	protected override float DurationSeconds
	{
		get
		{
			float dashesDuration = (settings.dashes.rowCount - 1) * settings.dashes.rowDelaySeconds + settings.dashes.durationSeconds;
			float squaresDuration = settings.squares.maximumDelaySeconds + settings.squares.maximumDurationSeconds;
			return Mathf.Max(dashesDuration, squaresDuration);
		}
	}

	public void Play(BurstBuilder burstBuilder, List<Color> colors)
	{
		rectangles.Clear();
		burstBuilder.AddDashes(rectangles, settings.dashes, colors, settings.startDistance);
		burstBuilder.AddSquares(rectangles, settings.squares, colors, settings.startDistance);
		Restart();
	}

	protected override void OnPopulateMesh(VertexHelper vertexHelper)
	{
		vertexHelper.Clear();
		foreach (FlyingRectangle rectangle in rectangles)
		{
			burstDrawer.Draw(vertexHelper, rectangle, settings.scaleOverLifetime);
		}
	}
}
