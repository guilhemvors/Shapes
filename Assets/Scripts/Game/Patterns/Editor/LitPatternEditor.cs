using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LitPattern))]
public class LitPatternEditor : Editor
{
	private readonly PatternPreview preview = new PatternPreview();
	private readonly LitPatternStepDrawer stepDrawer = new LitPatternStepDrawer();
	private bool isLooping = false;

	public override void OnInspectorGUI()
	{
		serializedObject.Update();
		SerializedProperty steps = serializedObject.FindProperty(nameof(LitPattern.steps));
		EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(LitPattern.difficulty)));
		DrawPreviewButtons(steps.arraySize > 0);

		// A button that changes the number or the order of the steps stops the loop, because the remaining indices are then wrong.
		bool isListChanged = false;
		for (int stepIndex = 0; stepIndex < steps.arraySize && !isListChanged; stepIndex++)
		{
			EditorGUILayout.BeginVertical(EditorStyles.helpBox);
			isListChanged = DrawStepButtons(steps, stepIndex);
			if (!isListChanged)
			{
				stepDrawer.Draw(steps.GetArrayElementAtIndex(stepIndex));
			}

			EditorGUILayout.EndVertical();
		}

		if (GUILayout.Button("Add step"))
		{
			AddStep(steps);
		}

		serializedObject.ApplyModifiedProperties();
		if (isListChanged)
		{
			GUIUtility.ExitGUI();
		}
	}

	// Keeps the Stop button in step with a preview that ends by itself.
	public override bool RequiresConstantRepaint()
	{
		return preview.IsPlaying;
	}

	private void OnDisable()
	{
		preview.Stop();
	}

	private void DrawPreviewButtons(bool hasSteps)
	{
		EditorGUILayout.BeginHorizontal();
		using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying || !hasSteps))
		{
			if (GUILayout.Button("Play pattern"))
			{
				preview.Play(target as LitPattern, isLooping);
			}
		}

		using (new EditorGUI.DisabledScope(!preview.IsPlaying))
		{
			if (GUILayout.Button("Stop"))
			{
				preview.Stop();
			}
		}

		bool wasLooping = isLooping;
		isLooping = GUILayout.Toggle(isLooping, "Loop", GUILayout.ExpandWidth(false));
		EditorGUILayout.EndHorizontal();
		if (isLooping != wasLooping && preview.IsPlaying)
		{
			preview.Play(target as LitPattern, isLooping);
		}

		if (!EditorApplication.isPlaying)
		{
			EditorGUILayout.HelpBox("Press Unity's Play button to play the pattern in the game.", MessageType.Info);
		}
	}

	// Returns true when a button changed the list.
	private bool DrawStepButtons(SerializedProperty steps, int stepIndex)
	{
		int stepCount = steps.arraySize;
		EditorGUILayout.BeginHorizontal();
		GUILayout.Label("Step " + (stepIndex + 1), EditorStyles.boldLabel);
		GUILayout.FlexibleSpace();
		bool isMovedUp = DrawSmallButton("Up", stepIndex > 0);
		bool isMovedDown = DrawSmallButton("Down", stepIndex < stepCount - 1);
		bool isDuplicated = DrawSmallButton("Duplicate", true);
		bool isRemoved = DrawSmallButton("Remove", true);
		EditorGUILayout.EndHorizontal();

		if (isMovedUp)
		{
			steps.MoveArrayElement(stepIndex, stepIndex - 1);
		}

		if (isMovedDown)
		{
			steps.MoveArrayElement(stepIndex, stepIndex + 1);
		}

		if (isDuplicated)
		{
			steps.InsertArrayElementAtIndex(stepIndex);
		}

		if (isRemoved)
		{
			steps.DeleteArrayElementAtIndex(stepIndex);
		}

		return isMovedUp || isMovedDown || isDuplicated || isRemoved;
	}

	private bool DrawSmallButton(string label, bool isEnabled)
	{
		using (new EditorGUI.DisabledScope(!isEnabled))
		{
			return GUILayout.Button(label, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
		}
	}

	private void AddStep(SerializedProperty steps)
	{
		LitPatternStep defaultStep = new LitPatternStep();
		// Unity copies the last step into the new one, so every value is set again.
		steps.arraySize++;
		SerializedProperty newStep = steps.GetArrayElementAtIndex(steps.arraySize - 1);
		newStep.FindPropertyRelative(nameof(LitPatternStep.tileIndices)).ClearArray();
		newStep.FindPropertyRelative(nameof(LitPatternStep.delaySeconds)).floatValue = defaultStep.delaySeconds;
		newStep.FindPropertyRelative(nameof(LitPatternStep.paletteIndex)).intValue = defaultStep.paletteIndex;
	}
}
