using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BoardVisibility
{
	public RectTransform screen = null;
	// These must not overlap each other, or the area they share is subtracted twice.
	public List<RectTransform> covers = new List<RectTransform>();

	public float GetVisibleShare(RectTransform tile)
	{
		Rect tileArea = GetScreenArea(tile);
		Rect areaOnScreen = Intersect(tileArea, screen.rect);
		float visibleSize = GetSize(areaOnScreen);
		foreach (RectTransform cover in covers)
		{
			Rect coveredArea = Intersect(areaOnScreen, GetScreenArea(cover));
			visibleSize -= GetSize(coveredArea);
		}

		return visibleSize / GetSize(tileArea);
	}

	private Rect GetScreenArea(RectTransform rectTransform)
	{
		Vector3 worldMinimum = rectTransform.TransformPoint(rectTransform.rect.min);
		Vector3 worldMaximum = rectTransform.TransformPoint(rectTransform.rect.max);
		Vector2 minimum = screen.InverseTransformPoint(worldMinimum);
		Vector2 maximum = screen.InverseTransformPoint(worldMaximum);
		return new Rect(minimum, maximum - minimum);
	}

	private Rect Intersect(Rect first, Rect second)
	{
		Vector2 minimum = Vector2.Max(first.min, second.min);
		Vector2 maximum = Vector2.Min(first.max, second.max);
		Vector2 size = Vector2.Max(Vector2.zero, maximum - minimum);
		return new Rect(minimum, size);
	}

	private float GetSize(Rect area)
	{
		return area.width * area.height;
	}
}
