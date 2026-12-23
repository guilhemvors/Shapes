using UnityEngine;

[CreateAssetMenu(fileName = "RoundSettings", menuName = "Shapes/Round Settings")]
public class RoundSettings : ScriptableObject
{
	public float roundSeconds = 0f;
	public int pointsPerTile = 0;
	public float wrongTapPenaltySeconds = 0f;
	public float litSeconds = 0f;
	public float lightIntervalSeconds = 0f;
}
