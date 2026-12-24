using UnityEngine;

[System.Serializable]
public class EffectPlayer
{
	public AudioSource audioSource = null;
	public GameOptions options = null;

	public void Play(AudioClip clip)
	{
		audioSource.PlayOneShot(clip, options.EffectsVolume);
	}
}
