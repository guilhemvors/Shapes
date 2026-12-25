using TMPro;
using UnityEngine;

[System.Serializable]
public class PulsingTimeText
{
	public TextMeshProUGUI text = null;
	public PopAnimation pulseAnimation = null;

	private int displayedSeconds = 0;

	public void Show(float remainingSeconds, bool isTimeLow)
	{
		int previousSeconds = displayedSeconds;
		ShowWithoutPulse(remainingSeconds);
		if (displayedSeconds > previousSeconds)
		{
			pulseAnimation.Rewind();
		}

		if (isTimeLow && displayedSeconds < previousSeconds)
		{
			pulseAnimation.Play();
		}
	}

	public void ShowWithoutPulse(float remainingSeconds)
	{
		const int SecondsPerMinute = 60;
		displayedSeconds = Mathf.CeilToInt(remainingSeconds);
		int minutes = displayedSeconds / SecondsPerMinute;
		int seconds = displayedSeconds % SecondsPerMinute;
		string formattedTime = string.Format("{0}:{1:00}", minutes, seconds);
		text.text = EqualWidthDigits.Format(formattedTime);
	}
}
