using System.Collections.Generic;
using UnityEngine;

// Replaces the settings of the running game with temporary copies, so that a preview changes neither the assets nor the best score.
public class PreviewSettings
{
	private readonly RoundSettings originalRoundSettings = null;
	private readonly PatternSettings originalPatternSettings = null;
	private readonly PatternSettings patternSettings = null;

	public bool IsLooping { get { return !float.IsPositiveInfinity(patternSettings.pauseSeconds); } }

	public PreviewSettings(ButtonContainer buttonContainer, LitPattern pattern, bool isLooping)
	{
		LitPatternPicker picker = buttonContainer.shapeGrid.lightSequence.picker;
		originalRoundSettings = buttonContainer.round.settings;
		originalPatternSettings = picker.settings;

		RoundSettings roundSettings = Object.Instantiate(originalRoundSettings);
		roundSettings.pointsPerTile = 0;
		roundSettings.wrongTapPenaltySeconds = 0f;
		buttonContainer.round.settings = roundSettings;

		// Both start times stay at 0, so the picker accepts a pattern of any difficulty.
		patternSettings = ScriptableObject.CreateInstance<PatternSettings>();
		patternSettings.arePatternsEnabled = true;
		patternSettings.patterns = new List<LitPattern> { pattern };
		float loopPauseSeconds = originalPatternSettings != null ? originalPatternSettings.pauseSeconds : 0f;
		patternSettings.pauseSeconds = isLooping ? loopPauseSeconds : float.PositiveInfinity;
		picker.settings = patternSettings;
	}

	public void Restore(ButtonContainer buttonContainer)
	{
		Object.DestroyImmediate(buttonContainer.round.settings);
		buttonContainer.round.settings = originalRoundSettings;
		buttonContainer.shapeGrid.lightSequence.picker.settings = originalPatternSettings;
	}

	public void Destroy()
	{
		Object.DestroyImmediate(patternSettings);
	}
}
