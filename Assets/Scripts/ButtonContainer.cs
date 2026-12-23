using UnityEngine;

public class ButtonContainer : MonoBehaviour
{
	public ShapeGrid shapeGrid = new ShapeGrid();
	public Round round = new Round();
	public EndScreen endScreen = null;

	private void Start()
	{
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

		if (shapeGrid.HasMissedShape)
		{
			round.BreakCombo();
		}

		shapeGrid.TurnOffExpiredShapes();
		shapeGrid.LightNextShape(round.settings);
		shapeGrid.BlinkExpiringShapes(round.settings.blinkSeconds);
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
	}

	public void OnShapeTapped(ButtonClickHandler button)
	{
		if (round.IsOver)
		{
			return;
		}

		if (button.shapeLight.IsLit)
		{
			PopAnimation bounceAnimation = button.tapFeedback.litTapAnimation;
			button.shapeLight.Press(bounceAnimation.DurationSeconds);
			bounceAnimation.Play();
			round.RewardTap(shapeGrid.colorPalette);
		}
		else
		{
			button.shapeLight.appearance.ShowUnlit();
			button.tapFeedback.wrongTapAnimation.Play();
			round.PenalizeTap();
		}
	}

	private void EndRound()
	{
		shapeGrid.TurnOffAllShapes();
		round.scoring.comboEffect.Clear();
		endScreen.Show(round.scoring.score, shapeGrid.colorPalette);
		enabled = false;
	}
}
