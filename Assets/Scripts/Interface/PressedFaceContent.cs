using UnityEngine;
using UnityEngine.UI;

// Added to a text or icon on a button, it follows the button face when the button image shows its pressed sprite.
public class PressedFaceContent : MonoBehaviour
{
	public Image buttonImage = null;
	public float faceDropInSpritePixels = 32f;

	private Vector2 restPosition = Vector2.zero;

	private void Awake()
	{
		RectTransform rectTransform = transform as RectTransform;
		restPosition = rectTransform.anchoredPosition;
	}

	private void OnEnable()
	{
		buttonImage.RegisterDirtyVerticesCallback(FollowFace);
		FollowFace();
	}

	private void OnDisable()
	{
		buttonImage.UnregisterDirtyVerticesCallback(FollowFace);
	}

	private void FollowFace()
	{
		bool isPressed = buttonImage.overrideSprite != buttonImage.sprite;
		float drop = isPressed ? faceDropInSpritePixels * GetSpriteScale() : 0f;
		RectTransform rectTransform = transform as RectTransform;
		rectTransform.anchoredPosition = restPosition + Vector2.down * drop;
	}

	private float GetSpriteScale()
	{
		if (buttonImage.type == Image.Type.Sliced)
		{
			return 1f / (buttonImage.pixelsPerUnit * buttonImage.pixelsPerUnitMultiplier);
		}

		return buttonImage.rectTransform.rect.height / buttonImage.sprite.rect.height;
	}
}
