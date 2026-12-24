using UnityEngine;

// Covers the game tiles from the first to the last, so that the start screen always has the layout of the game.
[ExecuteAlways]
public class TileSpan : MonoBehaviour
{
	public RectTransform firstTile = null;
	public RectTransform lastTile = null;

	private void LateUpdate()
	{
		// In edit mode, Unity calls LateUpdate before the references of a newly added component are set.
		if (firstTile == null || lastTile == null)
		{
			return;
		}

		// The tiles have no size until their layout group runs, after the first LateUpdate of a loaded scene.
		if (lastTile.rect.width <= 0f)
		{
			return;
		}

		Vector3 topLeft = firstTile.TransformPoint(new Vector3(firstTile.rect.xMin, firstTile.rect.yMax));
		Vector3 bottomRight = lastTile.TransformPoint(new Vector3(lastTile.rect.xMax, lastTile.rect.yMin));
		RectTransform rectTransform = transform as RectTransform;
		Vector3 diagonal = rectTransform.parent.InverseTransformVector(bottomRight - topLeft);
		rectTransform.position = (topLeft + bottomRight) / 2f;
		rectTransform.sizeDelta = new Vector2(diagonal.x, -diagonal.y);
	}
}
