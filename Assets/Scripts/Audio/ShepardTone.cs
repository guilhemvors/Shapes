using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShepardTone
{
	public ShepardToneSettings settings = null;

	private List<AudioClip> stepClips = new List<AudioClip>();

	public bool IsReady { get { return stepClips.Count > 0; } }

	public void Prepare()
	{
		if (settings == null || settings.popClip == null)
		{
			Debug.LogWarning("The Shepard tone has no settings or no pop clip, so lit taps are silent.");
			return;
		}

		ShepardToneBuilder builder = new ShepardToneBuilder(settings);
		for (int step = 0; step < settings.stepsPerOctave; step++)
		{
			AudioClip stepClip = builder.CreateStepClip(step);
			stepClips.Add(stepClip);
		}
	}

	public AudioClip GetStepClip(int step)
	{
		return stepClips[step % stepClips.Count];
	}
}
