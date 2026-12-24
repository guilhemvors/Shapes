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
		RectTransform optionsButton = endScreen.parent.Find("OptionsButton") as RectTransform;
		layout.CreateMirroredButton(root, "Debug", optionsButton, Toggle);

		RectTransform contentArea = layout.CreateArea("Content", root);
		content = contentArea.gameObject;
		content.SetActive(false);
		content.AddComponent<PausingMenu>();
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
		content.SetActive(!content.activeSelf);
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
