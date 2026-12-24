#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;

// Built in code, so that the scene of a release build contains no trace of it.
public class DebugPanel
{
	private readonly ButtonContainer buttonContainer = null;
	private readonly GameObject content = null;

	private DebugPanel(ButtonContainer buttonContainer)
	{
		this.buttonContainer = buttonContainer;
		Transform endScreen = buttonContainer.endScreen.transform;
		DebugPanelLayout layout = new DebugPanelLayout(endScreen.Find("Foreground/RestartButton").gameObject);
		RectTransform root = layout.CreateArea("DebugPanel", endScreen.parent);
		root.gameObject.SetActive(false);
		layout.CreateCornerButton(root, "Debug", new Rect(-60f, -185f, 110f, 100f), Toggle);

		RectTransform contentArea = layout.CreateArea("Content", root);
		content = contentArea.gameObject;
		content.SetActive(false);
		Object.Instantiate(endScreen.Find("Background"), contentArea, false);
		layout.CreateCornerButton(contentArea, "Close", new Rect(-60f, -60f, 260f, 130f), Toggle);

		RectTransform tools = layout.CreateToolList(contentArea);
		layout.CreateToolButton(tools, "Reset high score", buttonContainer.ResetHighScore);
		layout.CreateToolButton(tools, "Add 1000", AddPoints);
		root.gameObject.SetActive(true);
		layout.DrawAboveEndScreen(root);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Create()
	{
		ButtonContainer buttonContainer = Object.FindAnyObjectByType<ButtonContainer>();
		if (buttonContainer == null)
		{
			Debug.LogWarning("The scene has no ButtonContainer, so the debug panel was not created.");
			return;
		}

		new DebugPanel(buttonContainer);
	}

	private void Toggle()
	{
		bool isOpen = !content.activeSelf;
		content.SetActive(isOpen);
		// The whole game runs on scaled time, so this pauses it.
		Time.timeScale = isOpen ? 0f : 1f;
	}

	private void AddPoints()
	{
		const int Points = 1000;
		Round round = buttonContainer.round;
		if (!round.IsOver)
		{
			round.scoring.score.Increase(Points);
		}
	}
}
#endif
