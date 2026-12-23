using UnityEngine;

public class ButtonClickHandler : MonoBehaviour
{
	public ButtonContainer buttonContainer = null;
	public ShapeLight shapeLight = new ShapeLight();
	public TapFeedback tapFeedback = new TapFeedback();

	private void Awake()
	{
		shapeLight.appearance.RememberUnlitColor();
	}

	// Called by the onClick event of the Button component.
	public void OnClick()
	{
		buttonContainer.OnShapeTapped(this);
	}
}
