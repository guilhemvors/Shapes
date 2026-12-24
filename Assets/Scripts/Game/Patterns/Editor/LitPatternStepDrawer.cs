using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LitPatternStepDrawer
{
	public void Draw(SerializedProperty step)
	{
		SerializedProperty paletteIndex = step.FindPropertyRelative(nameof(LitPatternStep.paletteIndex));
		List<Color> paletteColors = FindPaletteColors();
		bool hasFixedColor = paletteIndex.intValue >= 0 && paletteIndex.intValue < paletteColors.Count;
		Color tileColor = hasFixedColor ? paletteColors[paletteIndex.intValue] : Color.white;

		EditorGUILayout.BeginHorizontal();
		DrawTiles(step.FindPropertyRelative(nameof(LitPatternStep.tileIndices)), tileColor);
		EditorGUILayout.BeginVertical();
		DrawDelay(step.FindPropertyRelative(nameof(LitPatternStep.delaySeconds)));
		DrawColorChoice(paletteIndex, paletteColors.Count);
		EditorGUILayout.EndVertical();
		EditorGUILayout.EndHorizontal();
	}

	private List<Color> FindPaletteColors()
	{
		ButtonContainer buttonContainer = Object.FindAnyObjectByType<ButtonContainer>();
		bool hasPalette = buttonContainer != null && buttonContainer.shapeGrid.colorPalette != null;
		return hasPalette ? buttonContainer.shapeGrid.colorPalette.GetColors() : new List<Color>();
	}

	private void DrawTiles(SerializedProperty tileIndices, Color tileColor)
	{
		const int ColumnCount = 3;
		const int TileCount = 9;
		const float TileSize = 28f;
		Rect grid = GUILayoutUtility.GetRect(ColumnCount * TileSize, ColumnCount * TileSize, GUILayout.ExpandWidth(false));
		for (int tileIndex = 0; tileIndex < TileCount; tileIndex++)
		{
			int column = tileIndex % ColumnCount;
			int row = tileIndex / ColumnCount;
			Rect tile = new Rect(grid.x + column * TileSize, grid.y + row * TileSize, TileSize - 2f, TileSize - 2f);
			DrawTile(tileIndices, tileIndex, tile, tileColor);
		}
	}

	private void DrawTile(SerializedProperty tileIndices, int tileIndex, Rect tile, Color tileColor)
	{
		int position = FindPosition(tileIndices, tileIndex);
		bool isLit = position >= 0;
		EditorGUI.DrawRect(tile, isLit ? tileColor : Color.gray);
		bool isTicked = GUI.Toggle(tile, isLit, GUIContent.none, GUIStyle.none);
		if (isTicked && !isLit)
		{
			tileIndices.arraySize++;
			tileIndices.GetArrayElementAtIndex(tileIndices.arraySize - 1).intValue = tileIndex;
		}

		if (!isTicked && isLit)
		{
			tileIndices.DeleteArrayElementAtIndex(position);
		}
	}

	private int FindPosition(SerializedProperty tileIndices, int tileIndex)
	{
		for (int position = 0; position < tileIndices.arraySize; position++)
		{
			if (tileIndices.GetArrayElementAtIndex(position).intValue == tileIndex)
			{
				return position;
			}
		}

		return -1;
	}

	private void DrawDelay(SerializedProperty delaySeconds)
	{
		float delay = EditorGUILayout.FloatField("Delay (s)", delaySeconds.floatValue);
		delaySeconds.floatValue = Mathf.Max(0f, delay);
	}

	private void DrawColorChoice(SerializedProperty paletteIndex, int paletteColorCount)
	{
		List<string> labels = new List<string> { "Random" };
		// A color beyond the current palette stays in the list, so that drawing the step does not change it.
		int colorCount = Mathf.Max(paletteColorCount, paletteIndex.intValue + 1);
		for (int colorNumber = 1; colorNumber <= colorCount; colorNumber++)
		{
			labels.Add("Palette color " + colorNumber);
		}

		int choice = EditorGUILayout.Popup("Color", paletteIndex.intValue + 1, labels.ToArray());
		paletteIndex.intValue = choice - 1;
	}
}
