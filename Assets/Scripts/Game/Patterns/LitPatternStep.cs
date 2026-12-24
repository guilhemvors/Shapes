using System.Collections.Generic;

[System.Serializable]
public class LitPatternStep
{
	public const int RandomPaletteIndex = -1;

	// Tiles are numbered from 0 at the top left, row by row.
	public List<int> tileIndices = new List<int>();
	public float delaySeconds = 0.5f;
	public int paletteIndex = RandomPaletteIndex;
}
