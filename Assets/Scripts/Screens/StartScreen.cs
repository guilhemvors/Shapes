using UnityEngine;

public class StartScreen : MonoBehaviour
{
	public StartCountdown startCountdown = null;
	public SocialLinks socialLinks = null;

	// The methods below are called by the onClick events of the start screen buttons.
	public void Play()
	{
		gameObject.SetActive(false);
		startCountdown.Play();
	}

	public void OpenFacebook()
	{
		Open(socialLinks.facebookAddress);
	}

	public void OpenX()
	{
		Open(socialLinks.xAddress);
	}

	public void OpenInstagram()
	{
		Open(socialLinks.instagramAddress);
	}

	private void Open(string address)
	{
		if (!string.IsNullOrWhiteSpace(address))
		{
			Application.OpenURL(address);
		}
	}
}
