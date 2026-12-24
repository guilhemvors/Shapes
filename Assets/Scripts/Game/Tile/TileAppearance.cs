using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class TileAppearance
{
	public Image image = null;
	public Sprite pressedSprite = null;

	private Color unlitColor = Color.clear;

	// The image color set in Button.prefab is the only place that stores the unlit color.
	public void RememberUnlitColor()
	{
		unlitColor = image.color;
	}

	public void ShowUnlit()
	{
		StopBlink();
		image.overrideSprite = null;
		image.color = unlitColor;
	}

	public void ShowLit(Color color)
	{
		image.color = color;
	}

	public void ShowPressed()
	{
		StopBlink();
		image.overrideSprite = pressedSprite;
	}

	public void ShowBlink(float remainingRatio)
	{
		const float FlashCount = 2f;
		const float FadedAlpha = 0.35f;
		float flashProgress = Mathf.Repeat(remainingRatio * FlashCount, 1f);
		float alpha = flashProgress > 0.5f ? FadedAlpha : 1f;
		image.canvasRenderer.SetAlpha(alpha);
	}

	private void StopBlink()
	{
		image.canvasRenderer.SetAlpha(1f);
	}
}
