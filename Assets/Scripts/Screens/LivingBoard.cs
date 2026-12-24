using System.Collections.Generic;
using UnityEngine;

public class LivingBoard : MonoBehaviour
{
	public LivingBoardSettings settings = null;
	public BoardGrid grid = new BoardGrid();
	public BoardVisibility visibility = new BoardVisibility();

	private void Start()
	{
		grid.Build(transform, visibility.screen.rect.size);
	}

	private void OnEnable()
	{
		InvokeRepeating(nameof(LightNextTile), settings.lightIntervalSeconds, settings.lightIntervalSeconds);
	}

	private void OnDisable()
	{
		// Unity keeps repeating the call while the object is hidden.
		CancelInvoke(nameof(LightNextTile));
	}

	private void LightNextTile()
	{
		List<FadeAnimation> availableTiles = grid.FindTiles(CanLight);
		if (availableTiles.Count == 0)
		{
			return;
		}

		FadeAnimation tile = RandomPicker.Pick(availableTiles);
		InterfaceColor litColor = RandomPicker.Pick(settings.litColors);
		tile.valueOverSeconds = settings.lightOpacityOverSeconds;
		tile.graphic.color = litColor.color;
		tile.Play();
	}

	private bool CanLight(FadeAnimation tile)
	{
		bool isLit = tile.graphic.color.a > 0f;
		RectTransform tileTransform = tile.transform as RectTransform;
		return !isLit && visibility.GetVisibleShare(tileTransform) >= settings.minimumVisibleShare;
	}
}
