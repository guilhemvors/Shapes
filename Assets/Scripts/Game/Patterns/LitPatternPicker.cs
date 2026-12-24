using System.Collections.Generic;

[System.Serializable]
public class LitPatternPicker
{
	public PatternSettings settings = null;

	// Returns null when the patterns are disabled, or when neither the current difficulty nor an easier one has a pattern.
	public LitPattern Pick(float elapsedSeconds, LitPattern previousPattern)
	{
		if (settings == null || !settings.arePatternsEnabled)
		{
			return null;
		}

		List<LitPattern> candidates = new List<LitPattern>();
		for (Difficulty difficulty = GetDifficulty(elapsedSeconds); candidates.Count == 0 && difficulty >= Difficulty.Easy; difficulty--)
		{
			candidates = FindPatterns(difficulty);
		}

		if (candidates.Count > 1)
		{
			candidates.Remove(previousPattern);
		}

		return candidates.Count > 0 ? RandomPicker.Pick(candidates) : null;
	}

	private Difficulty GetDifficulty(float elapsedSeconds)
	{
		if (elapsedSeconds >= settings.hardStartSeconds)
		{
			return Difficulty.Hard;
		}

		return elapsedSeconds >= settings.mediumStartSeconds ? Difficulty.Medium : Difficulty.Easy;
	}

	private List<LitPattern> FindPatterns(Difficulty difficulty)
	{
		return settings.patterns.FindAll(pattern => pattern != null && pattern.difficulty == difficulty && pattern.steps.Count > 0);
	}
}
