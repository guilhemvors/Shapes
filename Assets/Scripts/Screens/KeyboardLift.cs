using TMPro;
using UnityEngine;

public class KeyboardLift : MonoBehaviour
{
	public TMP_InputField inputField = null;

	private Vector2 restPosition = Vector2.zero;

	private void Awake()
	{
		RectTransform rectTransform = transform as RectTransform;
		restPosition = rectTransform.anchoredPosition;
	}

	private void LateUpdate()
	{
		// Unity does not reliably report the height of the Android keyboard, so this is above the tallest usual one.
		const float LiftedHeightRatio = 0.58f;
		bool isKeyboardOpen = TouchScreenKeyboard.isSupported && inputField.isFocused;
		RectTransform rectTransform = transform as RectTransform;
		RectTransform parent = rectTransform.parent as RectTransform;
		Vector2 liftedPosition = new Vector2(restPosition.x, parent.rect.height * LiftedHeightRatio);
		rectTransform.anchoredPosition = isKeyboardOpen ? liftedPosition : restPosition;
	}
}
