using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShapeGrid
{
	public List<ButtonClickHandler> buttons = new List<ButtonClickHandler>();
	public PaletteData colorPalette = null;

	private float nextLightTime = 0f;

	public bool HasMissedShape { get { return buttons.Exists(button => button.shapeLight.IsMissed); } }

	public void Reset()
	{
		nextLightTime = Time.time;
		TurnOffAllShapes();
	}

	public void TurnOffAllShapes()
	{
		foreach (ButtonClickHandler button in buttons)
		{
			button.shapeLight.TurnOff();
		}
	}

	public void TurnOffExpiredShapes()
	{
		foreach (ButtonClickHandler button in buttons)
		{
			if (button.shapeLight.HasExpired)
			{
				button.shapeLight.TurnOff();
			}
		}
	}

	public void LightNextShape(RoundSettings settings)
	{
		if (Time.time < nextLightTime)
		{
			return;
		}

		float lightIntervalSeconds = Random.Range(settings.minimumLightIntervalSeconds, settings.maximumLightIntervalSeconds);
		nextLightTime = Time.time + lightIntervalSeconds;
		List<ButtonClickHandler> unlitButtons = buttons.FindAll(button => button.shapeLight.IsUnlit);
		if (unlitButtons.Count > 0)
		{
			ButtonClickHandler nextButton = RandomPicker.Pick(unlitButtons);
			PaletteColor paletteColor = RandomPicker.Pick(colorPalette.paletteColors);
			nextButton.shapeLight.TurnOn(paletteColor.color, paletteColor.litSeconds);
		}
	}

	public void BlinkExpiringShapes(float blinkSeconds)
	{
		foreach (ButtonClickHandler button in buttons)
		{
			button.shapeLight.BlinkBeforeExpiry(blinkSeconds);
		}
	}

	public void SwitchColorPalette(PaletteData newColorPalette)
	{
		colorPalette = newColorPalette;
		foreach (ButtonClickHandler button in buttons)
		{
			if (button.shapeLight.IsLit)
			{
				PaletteColor paletteColor = RandomPicker.Pick(colorPalette.paletteColors);
				button.shapeLight.appearance.ShowLit(paletteColor.color);
			}
		}
	}
}
