using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Its object is active only while it counts down.
public class StartCountdown : MonoBehaviour
{
	public ButtonContainer buttonContainer = null;
	public CountdownText countdownText = new CountdownText();
	public List<CountdownStep> steps = new List<CountdownStep>();

	// Called by the start screen and by the onClick event of the restart button.
	public void Play()
	{
		buttonContainer.PrepareRound();
		gameObject.SetActive(true);
		// A second call restarts the countdown instead of running two.
		StopAllCoroutines();
		StartCoroutine(CountDown());
	}

	private IEnumerator CountDown()
	{
		foreach (CountdownStep step in steps)
		{
			countdownText.Show(step);
			yield return new WaitForSeconds(step.durationSeconds);
		}

		buttonContainer.StartRound();
		gameObject.SetActive(false);
	}
}
