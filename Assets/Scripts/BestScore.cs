using TMPro;
using UnityEngine;

[System.Serializable]
public class BestScore
{
	private const string StorageKey = "BestScore";

	public TextMeshProUGUI bestScoreText = null;

	public int PreviousScore { get; private set; } = 0;

	public void RememberPreviousScore()
	{
		PreviousScore = Load();
	}

	public void Show()
	{
		bestScoreText.text = "Best: " + Load();
	}

	public void Submit(int score)
	{
		if (score > Load())
		{
			Save(score);
		}
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	public void Reset()
	{
		PreviousScore = 0;
		Save(PreviousScore);
	}
#endif

	private void Save(int score)
	{
		PlayerPrefs.SetInt(StorageKey, score);
		PlayerPrefs.Save();
	}

	private int Load()
	{
		return PlayerPrefs.GetInt(StorageKey, 0);
	}
}
