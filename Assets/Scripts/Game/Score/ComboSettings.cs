using UnityEngine;

[CreateAssetMenu(fileName = "ComboSettings", menuName = "Shapes/Combo Settings")]
public class ComboSettings : ScriptableObject
{
	[Min(1)] public int correctTapsPerStage = 1;
}
