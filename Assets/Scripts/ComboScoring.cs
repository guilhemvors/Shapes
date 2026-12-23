[System.Serializable]
public class ComboScoring
{
	public Score score = new Score();
	public Combo combo = new Combo();

	public void Begin()
	{
		score.Begin();
		combo.Begin();
	}

	public void RewardTap(int pointsPerTile)
	{
		combo.Increase();
		score.Increase(pointsPerTile * combo.Stage);
	}
}
