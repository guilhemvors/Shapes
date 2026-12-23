using UnityEngine;

[System.Serializable]
public class RoundTimer
{
	public TimeGauge timeGauge = new TimeGauge();

	private float endTime = 0f;

	public bool IsOver { get { return Time.time >= endTime; } }

	public void Begin(float seconds)
	{
		endTime = Time.time + seconds;
	}

	public void RemoveSeconds(float seconds)
	{
		endTime -= seconds;
	}

	public void Show(RoundSettings settings)
	{
		float remainingSeconds = Mathf.Max(0f, endTime - Time.time);
		timeGauge.Show(remainingSeconds, settings);
	}
}
