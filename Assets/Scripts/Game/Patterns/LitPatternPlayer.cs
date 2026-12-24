using UnityEngine;

public class LitPatternPlayer
{
	private LitPattern pattern = null;
	private int nextStepIndex = 0;
	private float previousStepTime = 0f;

	public LitPattern Pattern { get { return pattern; } }
	public float PreviousStepTime { get { return previousStepTime; } }
	public bool IsFinished { get { return pattern == null || nextStepIndex >= pattern.steps.Count; } }

	public void Begin(LitPattern newPattern)
	{
		pattern = newPattern;
		nextStepIndex = 0;
		previousStepTime = Time.time;
	}

	// Returns null when no step is due.
	public LitPatternStep TakeDueStep()
	{
		if (IsFinished)
		{
			return null;
		}

		LitPatternStep nextStep = pattern.steps[nextStepIndex];
		float nextStepTime = previousStepTime + nextStep.delaySeconds;
		if (Time.time < nextStepTime)
		{
			return null;
		}

		nextStepIndex++;
		previousStepTime = nextStepTime;
		return nextStep;
	}
}
