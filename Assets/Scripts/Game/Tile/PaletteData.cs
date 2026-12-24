using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PaletteData", menuName = "Shapes/Palette Data")]
public class PaletteData : ScriptableObject
{
	public List<PaletteColor> paletteColors = new List<PaletteColor>();

	public List<Color> GetColors()
	{
		return paletteColors.ConvertAll(paletteColor => paletteColor.color);
	}
}
