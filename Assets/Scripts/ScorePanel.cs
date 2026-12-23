using TMPro;
using UnityEngine;

public class ScorePanel : MonoBehaviour
{
	public TextMeshProUGUI highScoreText = null;
	public TextMeshProUGUI otherScoreText = null;

	public void Show(int highScore, int otherScore)
	{
		highScoreText.text = highScore.ToString();
		otherScoreText.text = otherScore.ToString();
		gameObject.SetActive(true);
	}

	public void Hide()
	{
		gameObject.SetActive(false);
	}
}
