using UnityEngine;

public class LeaderboardPanel : MonoBehaviour
{
	public PlayerNameField playerNameField = new PlayerNameField();
	public RankingView rankingView = new RankingView();

	private readonly Leaderboard leaderboard = new Leaderboard();

	private void Awake()
	{
		leaderboard.Load();
	}

	public void AddRound(int roundScore)
	{
		playerNameField.Prefill(leaderboard.LastPlayerName);
		leaderboard.Add(playerNameField.PlayerName, roundScore);
		rankingView.Show(leaderboard.RankLatest());
	}

	// Called by the onValueChanged event of the name field.
	public void RenameRound()
	{
		leaderboard.RenameLatest(playerNameField.PlayerName);
		rankingView.Refresh();
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void ResetScores()
	{
		leaderboard.Reset();
		rankingView.Show(leaderboard.RankLatest());
	}
#endif
}
