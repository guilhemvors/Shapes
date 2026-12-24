using UnityEngine;

public class GamePause : MonoBehaviour
{
	private int openMenuCount = 0;

	public void AddOpenMenu()
	{
		openMenuCount++;
		ApplyTimeScale();
	}

	public void RemoveOpenMenu()
	{
		openMenuCount--;
		ApplyTimeScale();
	}

	// The whole game runs on scaled time, so this pauses it.
	private void ApplyTimeScale()
	{
		Time.timeScale = openMenuCount > 0 ? 0f : 1f;
	}
}
