using TMPro;
using UnityEngine;

public class ScorePanel : MonoBehaviour
{
	public TextMeshProUGUI highScoreText = null;
	public TextMeshProUGUI otherScoreText = null;

	public void Show(int highScore, int otherScore)
	{
		ShowHighScore(highScore);
		otherScoreText.text = otherScore.ToString();
		gameObject.SetActive(true);
	}

	public void ShowHighScore(int highScore)
	{
		highScoreText.text = highScore.ToString();
	}

	public void Hide()
	{
		gameObject.SetActive(false);
	}
}
