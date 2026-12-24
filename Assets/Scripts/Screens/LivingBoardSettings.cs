using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LivingBoardSettings", menuName = "Shapes/Living Board Settings")]
public class LivingBoardSettings : ScriptableObject
{
	public List<InterfaceColor> litColors = new List<InterfaceColor>();
	public float lightIntervalSeconds = 0f;
	// The last key sets how long a tile stays lit.
	public AnimationCurve lightOpacityOverSeconds = new AnimationCurve();
	// A tile lights up only if at least this part of it, from 0 to 1, is on screen and uncovered.
	public float minimumVisibleShare = 0f;
}
