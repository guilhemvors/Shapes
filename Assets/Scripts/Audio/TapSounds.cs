using UnityEngine;

[System.Serializable]
public class TapSounds
{
	public EffectPlayer effectPlayer = new EffectPlayer();
	public ShepardTone shepardTone = new ShepardTone();
	public AudioClip wrongTapClip = null;

	public void Prepare()
	{
		if (!shepardTone.IsReady)
		{
			shepardTone.Prepare();
		}
	}

	public void PlayLitTap(int step)
	{
		if (shepardTone.IsReady)
		{
			AudioClip stepClip = shepardTone.GetStepClip(step);
			effectPlayer.Play(stepClip);
		}
	}

	public void PlayWrongTap()
	{
		if (wrongTapClip != null)
		{
			effectPlayer.Play(wrongTapClip);
		}
	}
}
