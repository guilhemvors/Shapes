using UnityEngine;

[System.Serializable]
public class Combo
{
	public ComboSettings settings = null;
	public ComboText comboText = new ComboText();

	private int chainedTaps = 0;

	public int Stage
	{
		get
		{
			int startedStages = (chainedTaps + settings.correctTapsPerStage - 1) / settings.correctTapsPerStage;
			return Mathf.Min(startedStages, settings.maximumStage);
		}
	}

	public void Begin()
	{
		chainedTaps = 0;
		comboText.Hide();
	}

	// Returns whether the tap is celebrated: the stage went up or is at its maximum.
	public bool Increase()
	{
		int previousStage = Stage;
		chainedTaps++;
		bool isCelebrated = Stage > previousStage || Stage == settings.maximumStage;
		if (isCelebrated)
		{
			comboText.ShowUpgrade(Stage);
		}

		return isCelebrated;
	}

	public void Break()
	{
		if (chainedTaps > 0)
		{
			chainedTaps = 0;
			comboText.ShowFail();
		}
	}
}
