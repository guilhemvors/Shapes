using UnityEngine;

[System.Serializable]
public class LitTapSound
{
	public AudioSource audioSource = null;
	public GameOptions options = null;
	public ShepardTone shepardTone = new ShepardTone();

	public void Prepare()
	{
		if (!shepardTone.IsReady)
		{
			shepardTone.Prepare();
		}
	}

	public void Play(int step)
	{
		if (shepardTone.IsReady)
		{
			AudioClip stepClip = shepardTone.GetStepClip(step);
			audioSource.PlayOneShot(stepClip, options.EffectsVolume);
		}
	}
}
