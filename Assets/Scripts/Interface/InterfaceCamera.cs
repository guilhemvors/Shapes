using UnityEngine;

[ExecuteAlways]
public class InterfaceCamera : MonoBehaviour
{
	public InterfaceColor backgroundColor = null;
	public Camera backgroundCamera = null;

	private void OnEnable()
	{
		// In edit mode, Unity calls OnEnable before the references of a newly added component are set.
		if (backgroundColor != null && backgroundCamera != null)
		{
			backgroundCamera.backgroundColor = backgroundColor.color;
		}
	}
}
