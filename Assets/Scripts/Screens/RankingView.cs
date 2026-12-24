[System.Serializable]
public class RankingView
{
	public LeaderboardRow bestRow = null;
	public RankingList rankingList = null;

	private Ranking ranking = new Ranking();

	public void Show(Ranking shownRanking)
	{
		ranking = shownRanking;
		ShowBestRow();
		rankingList.Show(ranking);
	}

	public void Refresh()
	{
		ShowBestRow();
		rankingList.Refresh();
	}

	private void ShowBestRow()
	{
		bestRow.Show(ranking, 0);
	}
}
