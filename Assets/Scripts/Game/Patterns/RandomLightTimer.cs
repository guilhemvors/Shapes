using UnityEngine;

public class RandomLightTimer
{
	private float nextLightTime = 0f;

	public void Begin()
	{
		nextLightTime = Time.time;
	}

	// Returns true when a light is due, and draws the time of the next one.
	public bool TakeDueLight(RoundSettings settings)
	{
		if (Time.time < nextLightTime)
		{
			return false;
		}

		float lightIntervalSeconds = Random.Range(settings.minimumLightIntervalSeconds, settings.maximumLightIntervalSeconds);
		nextLightTime = Time.time + lightIntervalSeconds;
		return true;
	}
}
