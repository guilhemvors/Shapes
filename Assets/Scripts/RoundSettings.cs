using UnityEngine;

[CreateAssetMenu(fileName = "RoundSettings", menuName = "Shapes/Round Settings")]
public class RoundSettings : ScriptableObject
{
	public float roundSeconds = 0f;
	public int pointsPerTile = 0;
	public float wrongTapPenaltySeconds = 0f;
	public float coldestLitSeconds = 0f;
	public float warmestLitSeconds = 0f;
	public float blinkSeconds = 0f;
	public float minimumLightIntervalSeconds = 0f;
	public float maximumLightIntervalSeconds = 0f;
	public float lowTimeSeconds = 0f;
}
