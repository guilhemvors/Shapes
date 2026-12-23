using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Draws the whole burst in one mesh, and is enabled only while the burst is visible.
[RequireComponent(typeof(CanvasRenderer))]
public class BurstGraphic : Graphic
{
	public BurstSettings settings = null;

	// The capacity avoids memory allocations during a round.
	private List<FlyingRectangle> rectangles = new List<FlyingRectangle>(32);
	private BurstDrawer burstDrawer = new BurstDrawer();

	public void Play(BurstBuilder burstBuilder, List<Color> colors)
	{
		rectangles.Clear();
		burstBuilder.AddDashes(rectangles, settings.dashes, colors);
		burstBuilder.AddSquares(rectangles, settings.squares, colors);
		enabled = true;
	}

	public void Clear()
	{
		rectangles.Clear();
		enabled = false;
	}

	protected override void OnPopulateMesh(VertexHelper vertexHelper)
	{
		vertexHelper.Clear();
		foreach (FlyingRectangle rectangle in rectangles)
		{
			burstDrawer.Draw(vertexHelper, rectangle, settings.scaleOverLifetime);
		}
	}

	private void Update()
	{
		SetVerticesDirty();
		enabled = HasVisibleRectangle();
	}

	private bool HasVisibleRectangle()
	{
		bool hasVisibleRectangle = false;
		foreach (FlyingRectangle rectangle in rectangles)
		{
			hasVisibleRectangle |= Time.time < rectangle.startTime + rectangle.durationSeconds;
		}

		return hasVisibleRectangle;
	}
}
