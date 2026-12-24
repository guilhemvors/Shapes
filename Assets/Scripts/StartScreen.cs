using UnityEngine;

public class StartScreen : MonoBehaviour
{
	public ButtonContainer buttonContainer = null;
	public SocialLinks socialLinks = null;

	// The methods below are called by the onClick events of the start screen buttons.
	public void Play()
	{
		// The second tap of a double tap would otherwise hit an unlit tile and cost time.
		const float DoubleTapSeconds = 0.3f;
		if (!IsInvoking(nameof(StartGame)))
		{
			Invoke(nameof(StartGame), DoubleTapSeconds);
		}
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

	private void StartGame()
	{
		gameObject.SetActive(false);
		buttonContainer.StartRound();
	}

	private void Open(string address)
	{
		if (!string.IsNullOrWhiteSpace(address))
		{
			Application.OpenURL(address);
		}
	}
}
