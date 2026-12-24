using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Shows the entries from rank 2, and reuses just enough rows to fill the visible area.
public class RankingList : MonoBehaviour
{
	// The best entry has its own row above the list.
	private const int FirstRankingIndex = 1;
	private const float RowSpacing = 12f;

	public ScrollRect scrollRect = null;
	// The scene holds one row. The others are copies of it.
	public List<LeaderboardRow> rows = new List<LeaderboardRow>();

	private Ranking ranking = new Ranking();

	private float RowHeight { get { return GetRectTransform(rows[0]).rect.height; } }
	private float RowPitch { get { return RowHeight + RowSpacing; } }
	private float ViewportHeight { get { return scrollRect.viewport.rect.height; } }

	public void Show(Ranking shownRanking)
	{
		ranking = shownRanking;
		AddMissingRows();
		ScrollToRound();
		Refresh();
	}

	// Also called by the onValueChanged event of the scroll rect.
	public void Refresh()
	{
		int firstListIndex = Mathf.FloorToInt(scrollRect.content.anchoredPosition.y / RowPitch);
		firstListIndex = Mathf.Max(0, firstListIndex);
		for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
		{
			ShowRow(firstListIndex + rowIndex);
		}
	}

	private void AddMissingRows()
	{
		// One more row than fits is needed when the first and last rows are both partly visible.
		int neededRowCount = Mathf.CeilToInt(ViewportHeight / RowPitch) + 1;
		while (rows.Count < neededRowCount)
		{
			LeaderboardRow row = Instantiate(rows[0], scrollRect.content, false);
			rows.Add(row);
		}
	}

	private void ScrollToRound()
	{
		int listedCount = ranking.entries.Count - FirstRankingIndex;
		float contentHeight = Mathf.Max(0f, listedCount * RowPitch - RowSpacing);
		float roundCenter = (ranking.roundIndex - FirstRankingIndex) * RowPitch + RowHeight / 2f;
		float highestScroll = Mathf.Max(0f, contentHeight - ViewportHeight);
		float scroll = Mathf.Clamp(roundCenter - ViewportHeight / 2f, 0f, highestScroll);
		scrollRect.StopMovement();
		scrollRect.content.sizeDelta = new Vector2(0f, contentHeight);
		scrollRect.content.anchoredPosition = new Vector2(0f, scroll);
	}

	private void ShowRow(int listIndex)
	{
		// Keeps an entry on the same row while it stays visible, so that scrolling redraws only the new entries.
		LeaderboardRow row = rows[listIndex % rows.Count];
		GetRectTransform(row).anchoredPosition = new Vector2(0f, -listIndex * RowPitch);
		row.Show(ranking, listIndex + FirstRankingIndex);
	}

	private RectTransform GetRectTransform(LeaderboardRow row)
	{
		return row.transform as RectTransform;
	}
}
