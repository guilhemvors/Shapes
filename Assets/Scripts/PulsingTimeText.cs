using TMPro;
using UnityEngine;

[System.Serializable]
public class PulsingTimeText
{
	public TextMeshProUGUI text = null;
	public PopAnimation pulseAnimation = null;

	private int displayedSeconds = 0;

	public void Show(float remainingSeconds)
	{
		int previousSeconds = displayedSeconds;
		displayedSeconds = Mathf.CeilToInt(remainingSeconds);
		ShowDisplayedSeconds();
		if (displayedSeconds < previousSeconds)
		{
			pulseAnimation.Play();
		}
	}

	private void ShowDisplayedSeconds()
	{
		const int SecondsPerMinute = 60;
		int minutes = displayedSeconds / SecondsPerMinute;
		int seconds = displayedSeconds % SecondsPerMinute;
		text.text = string.Format("{0}:{1:00}", minutes, seconds);
	}
}
