using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ColorPalette", menuName = "Shapes/Color Palette")]
public class ColorPalette : ScriptableObject
{
	public List<Color> litColors = new List<Color>();

	// Returns 0 for the warmest color of the palette and 1 for the coldest.
	public float GetColdness(Color color)
	{
		List<float> hueDistanceList = litColors.ConvertAll(GetWarmHueDistance);
		float[] hueDistances = hueDistanceList.ToArray();
		float warmestDistance = Mathf.Min(hueDistances);
		float coldestDistance = Mathf.Max(hueDistances);
		float colorDistance = GetWarmHueDistance(color);
		return Mathf.InverseLerp(warmestDistance, coldestDistance, colorDistance);
	}

	private float GetWarmHueDistance(Color color)
	{
		const float WarmHueDegrees = 30f;
		const float DegreesPerTurn = 360f;
		Color.RGBToHSV(color, out float hue, out float saturation, out float brightness);
		float signedDistance = Mathf.DeltaAngle(WarmHueDegrees, hue * DegreesPerTurn);
		float distance = Mathf.Abs(signedDistance);
		// Whole degrees keep shades of one hue equally warm despite float imprecision.
		return Mathf.Round(distance);
	}
}
