using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class InterfaceGraphic : MonoBehaviour
{
	public InterfaceColor interfaceColor = null;
	public Graphic graphic = null;

	private void OnEnable()
	{
		// In edit mode, Unity calls OnEnable before the references of a newly added component are set.
		if (interfaceColor != null && graphic != null)
		{
			graphic.color = interfaceColor.color;
		}
	}
}
