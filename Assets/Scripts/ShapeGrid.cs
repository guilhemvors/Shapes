using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShapeGrid
{
	public List<ButtonClickHandler> buttons = new List<ButtonClickHandler>();
	public ShapePalette palette = new ShapePalette();

	private float nextLightTime = 0f;

	public void Reset()
	{
		nextLightTime = Time.time;
		TurnOffAllShapes();
		foreach (ButtonClickHandler button in buttons)
		{
			ShowRandomShape(button.shapeLight);
		}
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

		nextLightTime = Time.time + settings.lightIntervalSeconds;
		List<ButtonClickHandler> unlitButtons = buttons.FindAll(button => !button.shapeLight.IsLit);
		if (unlitButtons.Count > 0)
		{
			ButtonClickHandler nextButton = RandomPicker.Pick(unlitButtons);
			ShowRandomShape(nextButton.shapeLight);
			nextButton.shapeLight.TurnOn(PickLitColor(), settings.litSeconds);
		}
	}

	public void SwitchColorPalette(ColorPalette colorPalette)
	{
		palette.colorPalette = colorPalette;
		foreach (ButtonClickHandler button in buttons)
		{
			if (button.shapeLight.IsLit)
			{
				button.shapeLight.ChangeColor(PickLitColor());
			}
		}
	}

	private Color PickLitColor()
	{
		return RandomPicker.Pick(palette.colorPalette.litColors);
	}

	private void ShowRandomShape(ShapeLight shapeLight)
	{
		shapeLight.image.sprite = RandomPicker.Pick(palette.sprites);
	}
}
