using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FadeAnimation : CurveAnimation
{
	[FormerlySerializedAs("text")] public Graphic graphic = null;

	protected override void ApplyValue(float value)
	{
		Color color = graphic.color;
		color.a = value;
		graphic.color = color;
	}
}
