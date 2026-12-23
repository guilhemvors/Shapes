using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ShapeLight
{
	public Image image = null;

	private Color unlitColor = Color.clear;
	private float expirationTime = 0f;

	public bool IsLit { get { return expirationTime > 0f; } }
	public bool HasExpired { get { return IsLit && Time.time >= expirationTime; } }

	// The image color set in Button.prefab is the only place that stores the unlit color.
	public void RememberUnlitColor()
	{
		unlitColor = image.color;
	}

	public void TurnOn(Color color, float duration)
	{
		image.color = color;
		expirationTime = Time.time + duration;
	}

	public void ChangeColor(Color color)
	{
		image.color = color;
	}

	public void TurnOff()
	{
		image.color = unlitColor;
		expirationTime = 0f;
	}
}
