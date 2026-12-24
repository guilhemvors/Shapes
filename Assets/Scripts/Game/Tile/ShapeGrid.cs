using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShapeGrid
{
	public List<ButtonClickHandler> buttons = new List<ButtonClickHandler>();
	public PaletteData colorPalette = null;
	public LightSequence lightSequence = new LightSequence();

	public bool HasMissedShape { get { return buttons.Exists(button => button.shapeLight.IsMissed); } }

	public void Reset()
	{
		lightSequence.Begin();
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

	public void LightNextShapes(RoundSettings settings, float elapsedSeconds)
	{
		lightSequence.BeginDuePattern(elapsedSeconds);
		LitPatternStep dueStep = lightSequence.TakeDueStep();
		if (dueStep != null)
		{
			LightStep(dueStep);
		}
		else if (!lightSequence.HasPattern && lightSequence.TakeDueRandomLight(settings))
		{
			LightRandomShape();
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

	private void LightStep(LitPatternStep step)
	{
		bool hasFixedColor = step.paletteIndex >= 0 && step.paletteIndex < colorPalette.paletteColors.Count;
		PaletteColor paletteColor = hasFixedColor ? colorPalette.paletteColors[step.paletteIndex] : RandomPicker.Pick(colorPalette.paletteColors);
		foreach (int tileIndex in step.tileIndices)
		{
			ShapeLight shapeLight = buttons[tileIndex].shapeLight;
			if (shapeLight.IsUnlit)
			{
				shapeLight.TurnOn(paletteColor.color, paletteColor.litSeconds);
			}
		}
	}

	private void LightRandomShape()
	{
		List<ButtonClickHandler> unlitButtons = buttons.FindAll(button => button.shapeLight.IsUnlit);
		if (unlitButtons.Count > 0)
		{
			ButtonClickHandler nextButton = RandomPicker.Pick(unlitButtons);
			PaletteColor paletteColor = RandomPicker.Pick(colorPalette.paletteColors);
			nextButton.shapeLight.TurnOn(paletteColor.color, paletteColor.litSeconds);
		}
	}
}
