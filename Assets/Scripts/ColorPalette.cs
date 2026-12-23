using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ColorPalette", menuName = "Shapes/Color Palette")]
public class ColorPalette : ScriptableObject
{
	public List<Color> litColors = new List<Color>();
	public Color restartLabelColor = Color.black;

	public Color RestartButtonColor { get { return litColors[0]; } }
}
