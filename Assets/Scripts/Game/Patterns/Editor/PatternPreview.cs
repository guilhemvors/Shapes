using UnityEditor;
using UnityEngine;

public class PatternPreview
{
	private ButtonContainer buttonContainer = null;
	private PreviewSettings previewSettings = null;
	private float previousTime = 0f;

	public bool IsPlaying { get { return previewSettings != null; } }

	public void Play(LitPattern pattern, bool isLooping)
	{
		Stop();
		buttonContainer = Object.FindAnyObjectByType<ButtonContainer>();
		if (buttonContainer == null)
		{
			Debug.LogWarning("The scene has no ButtonContainer, so the pattern was not played.");
			return;
		}

		if (!buttonContainer.enabled)
		{
			StartRound();
		}

		previewSettings = new PreviewSettings(buttonContainer, pattern, isLooping);
		previousTime = Time.time;
		buttonContainer.shapeGrid.Reset();
		EditorApplication.update += Update;
	}

	public void Stop()
	{
		if (!IsPlaying)
		{
			return;
		}

		EditorApplication.update -= Update;
		// The game no longer exists when Play mode has ended.
		if (buttonContainer != null)
		{
			previewSettings.Restore(buttonContainer);
			buttonContainer.shapeGrid.Reset();
		}

		previewSettings.Destroy();
		previewSettings = null;
	}

	private void StartRound()
	{
		StartScreen startScreen = Object.FindAnyObjectByType<StartScreen>();
		if (startScreen != null)
		{
			startScreen.gameObject.SetActive(false);
		}

		buttonContainer.StartRound();
	}

	private void Update()
	{
		if (!EditorApplication.isPlaying || buttonContainer == null)
		{
			Stop();
			return;
		}

		buttonContainer.round.timer.Postpone(Time.time - previousTime);
		previousTime = Time.time;
		ShapeGrid shapeGrid = buttonContainer.shapeGrid;
		bool isPatternOver = shapeGrid.lightSequence.HasPattern && shapeGrid.lightSequence.IsPatternFinished;
		if (isPatternOver && !previewSettings.IsLooping && shapeGrid.buttons.TrueForAll(button => button.shapeLight.IsUnlit))
		{
			Stop();
		}
	}
}
