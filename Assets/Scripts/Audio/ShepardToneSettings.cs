using UnityEngine;

[CreateAssetMenu(fileName = "ShepardToneSettings", menuName = "Shapes/Shepard Tone Settings")]
public class ShepardToneSettings : ScriptableObject
{
	public AudioClip popClip = null;
	[Min(1)] public int stepsPerOctave = 1;
	[Min(1)] public int layerCount = 1;
	[Min(0.1f)] public float centerPitch = 1f;
	[Min(0.1f)] public float curveWidthOctaves = 1f;
	[Range(0f, 1f)] public float volume = 0f;
}
