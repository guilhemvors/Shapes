using UnityEngine;

[System.Serializable]
public class RoundTimer
{
	public TimeGauge timeGauge = new TimeGauge();

	private float startTime = 0f;
	private float endTime = 0f;

	public bool IsOver { get { return Time.time >= endTime; } }
	public float ElapsedSeconds { get { return Time.time - startTime; } }
	private float RemainingSeconds { get { return Mathf.Max(0f, endTime - Time.time); } }

	public void Begin(float seconds)
	{
		startTime = Time.time;
		endTime = startTime + seconds;
		timeGauge.Reset();
	}

	public void ApplyPenalty(float seconds)
	{
		endTime -= seconds;
		timeGauge.ShowPenalty(RemainingSeconds);
	}

#if UNITY_EDITOR
	public void Postpone(float seconds)
	{
		startTime += seconds;
		endTime += seconds;
	}
#endif

	public void Show(RoundSettings settings)
	{
		timeGauge.Show(RemainingSeconds, settings);
	}
}
