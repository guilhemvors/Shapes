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

	public void Increase()
	{
		int previousStage = Stage;
		chainedTaps++;
		if (Stage > previousStage)
		{
			comboText.ShowUpgrade(Stage);
		}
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
