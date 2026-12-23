using UnityEngine;

public class ButtonContainer : MonoBehaviour
{
	public ShapeGrid shapeGrid = new ShapeGrid();
	public Round round = new Round();
	public EndScreen endScreen = null;

	private void Start()
	{
		SwitchColorPalette(shapeGrid.palette.colorPalette);
		StartRound();
	}

	private void Update()
	{
		round.ShowRemainingTime();
		if (round.IsOver)
		{
			EndRound();
			return;
		}

		shapeGrid.TurnOffExpiredShapes();
		shapeGrid.LightNextShape(round.settings);
	}

	// Also called by the onClick event of the restart button.
	public void StartRound()
	{
		endScreen.Hide();
		shapeGrid.Reset();
		round.Begin();
		enabled = true;
	}

	public void SwitchColorPalette(ColorPalette colorPalette)
	{
		if (colorPalette == null || colorPalette.litColors.Count == 0)
		{
			Debug.LogWarning("The color palette is missing or has no lit color, so it was not applied.");
			return;
		}

		shapeGrid.SwitchColorPalette(colorPalette);
		endScreen.ApplyPalette(colorPalette);
	}

	public void OnShapeTapped(ButtonClickHandler button)
	{
		if (round.IsOver)
		{
			return;
		}

		if (button.shapeLight.IsLit)
		{
			button.shapeLight.TurnOff();
			button.tapFeedback.litTapAnimation.Play();
			round.RewardTap();
		}
		else
		{
			button.tapFeedback.wrongTapAnimation.Play();
			round.PenalizeTap();
		}
	}

	private void EndRound()
	{
		shapeGrid.TurnOffAllShapes();
		endScreen.Show(round.score);
		enabled = false;
	}
}
