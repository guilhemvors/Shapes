using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShapeGrid
{
	public List<ButtonClickHandler> buttons = new List<ButtonClickHandler>();
	public ColorPalette colorPalette = null;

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
			Color litColor = RandomPicker.Pick(colorPalette.litColors);
			float coldness = colorPalette.GetColdness(litColor);
			float litSeconds = Mathf.Lerp(settings.warmestLitSeconds, settings.coldestLitSeconds, coldness);
			nextButton.shapeLight.TurnOn(litColor, litSeconds);
		}
	}

	public void BlinkExpiringShapes(float blinkSeconds)
	{
		foreach (ButtonClickHandler button in buttons)
		{
			button.shapeLight.BlinkBeforeExpiry(blinkSeconds);
		}
	}

	public void SwitchColorPalette(ColorPalette newColorPalette)
	{
		colorPalette = newColorPalette;
		foreach (ButtonClickHandler button in buttons)
		{
			if (button.shapeLight.IsLit)
			{
				Color litColor = RandomPicker.Pick(colorPalette.litColors);
				button.shapeLight.appearance.ShowLit(litColor);
			}
		}
	}
}
