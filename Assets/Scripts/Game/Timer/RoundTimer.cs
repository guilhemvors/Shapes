using UnityEngine;

[System.Serializable]
public class RoundTimer
{
	public TimeGauge timeGauge = new TimeGauge();

	private float endTime = 0f;

	public bool IsOver { get { return Time.time >= endTime; } }
	private float RemainingSeconds { get { return Mathf.Max(0f, endTime - Time.time); } }

	public void Begin(float seconds)
	{
		endTime = Time.time + seconds;
		timeGauge.Reset();
	}

	public void ApplyPenalty(float seconds)
	{
		endTime -= seconds;
		timeGauge.ShowPenalty(RemainingSeconds);
	}

	public void Show(RoundSettings settings)
	{
		timeGauge.Show(RemainingSeconds, settings);
	}
}
