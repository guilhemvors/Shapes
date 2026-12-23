using UnityEngine;

public abstract class CurveAnimation : MonoBehaviour
{
	public AnimationCurve valueOverSeconds = new AnimationCurve();

	private float startTime = 0f;

	public float DurationSeconds { get { return valueOverSeconds[valueOverSeconds.length - 1].time; } }

	protected float ElapsedSeconds { get { return Time.time - startTime; } }

	public void Play()
	{
		enabled = true;
		startTime = Time.time;
		ApplyCurrentValue();
	}

	public void Rewind()
	{
		enabled = false;
		float startValue = valueOverSeconds.Evaluate(0f);
		ApplyValue(startValue);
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
		float value = valueOverSeconds.Evaluate(ElapsedSeconds);
		ApplyValue(value);
	}
}
