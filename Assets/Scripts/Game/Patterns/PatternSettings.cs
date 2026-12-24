using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PatternSettings", menuName = "Shapes/Pattern Settings")]
public class PatternSettings : ScriptableObject
{
	public bool arePatternsEnabled = false;
	public List<LitPattern> patterns = new List<LitPattern>();
	public float mediumStartSeconds = 0f;
	public float hardStartSeconds = 0f;
	public float pauseSeconds = 0f;
}
