using System.Collections.Generic;
using UnityEngine;

// The look and the motion are set in the particle systems. Only their colors come from the palette.
[System.Serializable]
public class ParticleEffect
{
	// Plays and clears its child particle systems with it.
	public ParticleSystem rootParticles = null;

	public void Show(PaletteData colorPalette)
	{
		Clear();
		Gradient gradient = CreateGradient(colorPalette.GetColors());
		foreach (ParticleSystem particles in rootParticles.GetComponentsInChildren<ParticleSystem>())
		{
			ParticleSystem.MainModule main = particles.main;
			ParticleSystem.MinMaxGradient startColor = main.startColor;
			startColor.gradient = gradient;
			main.startColor = startColor;
		}

		rootParticles.Play();
	}

	public void Clear()
	{
		rootParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}

	// Gives each color an equal band, without blending between the bands.
	private Gradient CreateGradient(List<Color> colors)
	{
		// Unity gradients hold 8 colors at most.
		const int MaximumColorCount = 8;
		int colorCount = Mathf.Min(colors.Count, MaximumColorCount);
		GradientColorKey[] colorKeys = new GradientColorKey[colorCount];
		for (int colorIndex = 0; colorIndex < colorCount; colorIndex++)
		{
			float bandEnd = (colorIndex + 1f) / colorCount;
			colorKeys[colorIndex] = new GradientColorKey(colors[colorIndex], bandEnd);
		}

		Gradient gradient = new Gradient();
		gradient.mode = GradientMode.Fixed;
		gradient.colorKeys = colorKeys;
		return gradient;
	}
}
