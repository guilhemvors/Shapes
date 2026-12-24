using UnityEngine;

public class ButtonContainer : MonoBehaviour
{
	public ShapeGrid shapeGrid = new ShapeGrid();
	public Round round = new Round();
	public EndScreen endScreen = null;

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
		shapeGrid.LightNextShapes(round.settings, round.timer.ElapsedSeconds);
		shapeGrid.BlinkExpiringShapes(round.settings.blinkSeconds);
	}

	// Called by the start screen and by the onClick event of the restart button.
	public void StartRound()
	{
		endScreen.Hide();
		shapeGrid.Reset();
		round.Begin();
		enabled = true;
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void ResetHighScore()
	{
		round.scoring.score.ResetBestScore();
		endScreen.ShowResetHighScore();
	}
#endif

	public void SwitchColorPalette(PaletteData colorPalette)
	{
		if (colorPalette == null || colorPalette.paletteColors.Count == 0)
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
		round.scoring.tapReward.comboEffect.Clear();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		// Adding 0 saves the score again if the best score was reset after the last point.
		round.scoring.score.Increase(0);
#endif
		endScreen.Show(round.scoring.score, shapeGrid.colorPalette);
		enabled = false;
	}
}
