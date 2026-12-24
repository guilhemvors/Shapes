using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BoardGrid
{
	public GridLayoutGroup gameTileLayout = null;
	public FadeAnimation tilePrefab = null;

	private List<FadeAnimation> tiles = new List<FadeAnimation>();

	// The middle tile is at the center of the parent, and the others fill the screen around it.
	public void Build(Transform parent, Vector2 screenSize)
	{
		Vector2 tileStep = gameTileLayout.cellSize + gameTileLayout.spacing;
		int columnReach = Mathf.CeilToInt(screenSize.x / 2f / tileStep.x);
		int rowReach = Mathf.CeilToInt(screenSize.y / tileStep.y);
		int columnCount = 2 * columnReach + 1;
		int tileCount = columnCount * (2 * rowReach + 1);
		for (int tileIndex = 0; tileIndex < tileCount; tileIndex++)
		{
			Vector2 cell = new Vector2(tileIndex % columnCount - columnReach, tileIndex / columnCount - rowReach);
			AddTile(parent, Vector2.Scale(cell, tileStep));
		}
	}

	public List<FadeAnimation> FindTiles(System.Predicate<FadeAnimation> condition)
	{
		return tiles.FindAll(condition);
	}

	private void AddTile(Transform parent, Vector2 position)
	{
		FadeAnimation tile = Object.Instantiate(tilePrefab, parent);
		RectTransform rectTransform = tile.transform as RectTransform;
		rectTransform.sizeDelta = gameTileLayout.cellSize;
		rectTransform.anchoredPosition = position;
		tiles.Add(tile);
	}
}
