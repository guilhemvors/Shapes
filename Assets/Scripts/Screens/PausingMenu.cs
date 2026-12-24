using UnityEngine;

// Pauses the game while its object is displayed.
public class PausingMenu : MonoBehaviour
{
	private GamePause gamePause = null;

	private void Awake()
	{
		gamePause = GetComponentInParent<GamePause>();
		if (gamePause == null)
		{
			Debug.LogWarning("No parent of this menu has a GamePause, so the menu does not pause the game.", this);
			enabled = false;
		}
	}

	private void OnEnable()
	{
		gamePause.AddOpenMenu();
	}

	private void OnDisable()
	{
		// Unity also calls this when Awake turns the component off.
		if (gamePause != null)
		{
			gamePause.RemoveOpenMenu();
		}
	}
}
