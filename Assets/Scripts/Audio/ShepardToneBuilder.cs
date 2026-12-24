using UnityEngine;

// Mixes copies of the pop, one octave apart. The volume of each copy depends only on its pitch,
// so the highest copy fades out while a new low one fades in and the scale can rise forever.
public class ShepardToneBuilder
{
	private ShepardToneSettings settings = null;
	private float[] popSamples = null;

	public ShepardToneBuilder(ShepardToneSettings settings)
	{
		this.settings = settings;
		popSamples = new float[settings.popClip.samples];
		settings.popClip.GetData(popSamples, 0);
	}

	public AudioClip CreateStepClip(int step)
	{
		float lowestOctave = (float)step / settings.stepsPerOctave - settings.layerCount / 2f;
		int sampleCount = GetSampleCount(lowestOctave);
		float[] samples = new float[sampleCount];
		for (int layerIndex = 0; layerIndex < settings.layerCount; layerIndex++)
		{
			AddLayer(samples, lowestOctave + layerIndex);
		}

		MatchPopLoudness(samples);
		AudioClip stepClip = AudioClip.Create("Step " + step, sampleCount, 1, settings.popClip.frequency, false);
		stepClip.SetData(samples, 0);
		return stepClip;
	}

	private void AddLayer(float[] samples, float octave)
	{
		float pitch = GetPitch(octave);
		float curvePosition = octave / settings.curveWidthOctaves;
		float layerVolume = Mathf.Exp(-0.5f * curvePosition * curvePosition);
		int layerSampleCount = GetSampleCount(octave);
		for (int sampleIndex = 0; sampleIndex < layerSampleCount; sampleIndex++)
		{
			float popPosition = sampleIndex * pitch;
			int popIndex = (int)popPosition;
			float sample = Mathf.Lerp(popSamples[popIndex], popSamples[popIndex + 1], popPosition - popIndex);
			samples[sampleIndex] += sample * layerVolume;
		}
	}

	private void MatchPopLoudness(float[] samples)
	{
		float loudnessRatio = Mathf.Sqrt(GetEnergy(popSamples) / GetEnergy(samples));
		for (int sampleIndex = 0; sampleIndex < samples.Length; sampleIndex++)
		{
			samples[sampleIndex] *= loudnessRatio * settings.volume;
		}
	}

	private float GetEnergy(float[] samples)
	{
		float energy = 0f;
		foreach (float sample in samples)
		{
			energy += sample * sample;
		}

		return energy;
	}

	private float GetPitch(float octave)
	{
		return settings.centerPitch * Mathf.Pow(2f, octave);
	}

	private int GetSampleCount(float octave)
	{
		return Mathf.FloorToInt((popSamples.Length - 1) / GetPitch(octave));
	}
}
