using TMPro;
using UnityEngine;

// The border size is set in the text material, which must have its underlay turned on.
public class TextBorder : MonoBehaviour
{
	public InterfaceColor interfaceColor = null;
	public TextMeshProUGUI text = null;

	private void Awake()
	{
		Material material = text.fontMaterial;
		material.SetColor(ShaderUtilities.ID_UnderlayColor, interfaceColor.color);
	}
}
