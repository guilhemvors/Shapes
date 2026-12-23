using UnityEngine;

public abstract class CurveAnimation : MonoBehaviour
{
	public AnimationCurve valueOverSeconds = new AnimationCurve();

	private float startTime = 0f;

	public void Play()
	{
		enabled = true;
		startTime = Time.time;
		ApplyCurrentValue();
	}

	protected abstract void ApplyValue(float value);

	private void OnEnable()
	{
		startTime = Time.time;
		ApplyCurrentValue();
	}

	private void Update()
	{
		ApplyCurrentValue();
	}

	private void ApplyCurrentValue()
	{
		float value = valueOverSeconds.Evaluate(Time.time - startTime);
		ApplyValue(value);
	}
}
