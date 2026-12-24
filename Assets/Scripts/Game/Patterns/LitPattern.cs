using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LitPattern", menuName = "Shapes/Lit Pattern")]
public class LitPattern : ScriptableObject
{
	public Difficulty difficulty = Difficulty.Easy;
	public List<LitPatternStep> steps = new List<LitPatternStep>();
}
