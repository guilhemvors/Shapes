#if UNITY_EDITOR || DEVELOPMENT_BUILD
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DebugPanelLayout
{
	private readonly GameObject buttonTemplate = null;

	public DebugPanelLayout(GameObject buttonTemplate)
	{
		this.buttonTemplate = buttonTemplate;
	}

	public RectTransform CreateArea(string name, Transform parent)
	{
		GameObject area = new GameObject(name, typeof(RectTransform));
		RectTransform rectTransform = area.transform as RectTransform;
		rectTransform.SetParent(parent, false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		return rectTransform;
	}

	// Unity ignores the sorting override while the area is inactive.
	public void DrawAboveEndScreen(RectTransform area)
	{
		const int AboveEndScreenOrder = 3;
		Canvas canvas = area.gameObject.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		canvas.sortingOrder = AboveEndScreenOrder;
		area.gameObject.AddComponent<GraphicRaycaster>();
	}

	public RectTransform CreateToolList(Transform parent)
	{
		RectTransform tools = CreateArea("Tools", parent);
		tools.offsetMin = new Vector2(60f, 60f);
		tools.offsetMax = new Vector2(-60f, -250f);
		VerticalLayoutGroup layoutGroup = tools.gameObject.AddComponent<VerticalLayoutGroup>();
		layoutGroup.spacing = 30f;
		layoutGroup.childControlHeight = false;
		layoutGroup.childForceExpandHeight = false;
		return tools;
	}

	public void CreateToolButton(Transform tools, string text, UnityAction action)
	{
		CreateButton(tools, text, new Vector2(960f, 140f), action);
	}

	// The placement position is relative to the top right corner of the parent.
	public void CreateCornerButton(Transform parent, string text, Rect placement, UnityAction action)
	{
		RectTransform button = CreateButton(parent, text, placement.size, action);
		button.anchorMin = Vector2.one;
		button.anchorMax = Vector2.one;
		button.pivot = Vector2.one;
		button.anchoredPosition = placement.position;
	}

	private RectTransform CreateButton(Transform parent, string text, Vector2 size, UnityAction action)
	{
		GameObject buttonObject = Object.Instantiate(buttonTemplate, parent, false);
		buttonObject.name = text;
		Button button = buttonObject.GetComponent<Button>();
		button.onClick = new Button.ButtonClickedEvent();
		button.onClick.AddListener(action);

		TextMeshProUGUI label = buttonObject.GetComponentInChildren<TextMeshProUGUI>();
		label.text = text;
		label.enableAutoSizing = true;
		label.fontSizeMax = 56f;
		label.rectTransform.sizeDelta = new Vector2(size.x - 20f, 70f);

		RectTransform rectTransform = buttonObject.transform as RectTransform;
		rectTransform.sizeDelta = size;
		return rectTransform;
	}
}
#endif
