using TMPro;
using UnityEngine;

[System.Serializable]
public class RoundTimer
{
	public TextMeshProUGUI timeText = null;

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

	public void Show()
	{
		const int SecondsPerMinute = 60;
		float remainingSeconds = Mathf.Max(0f, endTime - Time.time);
		int displayedSeconds = Mathf.CeilToInt(remainingSeconds);
		int minutes = displayedSeconds / SecondsPerMinute;
		int seconds = displayedSeconds % SecondsPerMinute;
		timeText.text = string.Format("{0}:{1:00}", minutes, seconds);
	}
}
