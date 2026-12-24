using UnityEngine;

[System.Serializable]
public class LightSequence
{
	public LitPatternPicker picker = new LitPatternPicker();

	private readonly LitPatternPlayer player = new LitPatternPlayer();
	private readonly RandomLightTimer randomLightTimer = new RandomLightTimer();

	public bool HasPattern { get { return player.Pattern != null; } }
	public bool IsPatternFinished { get { return player.IsFinished; } }

	public void Begin()
	{
		player.Begin(null);
		randomLightTimer.Begin();
	}

	public void BeginDuePattern(float elapsedSeconds)
	{
		if (player.IsFinished && IsPauseOver())
		{
			LitPattern nextPattern = picker.Pick(elapsedSeconds, player.Pattern);
			player.Begin(nextPattern);
		}
	}

	public LitPatternStep TakeDueStep()
	{
		return player.TakeDueStep();
	}

	public bool TakeDueRandomLight(RoundSettings settings)
	{
		return randomLightTimer.TakeDueLight(settings);
	}

	private bool IsPauseOver()
	{
		return !HasPattern || Time.time >= player.PreviousStepTime + picker.settings.pauseSeconds;
	}
}
