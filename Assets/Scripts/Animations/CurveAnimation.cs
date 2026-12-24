using UnityEngine;

public abstract class CurveAnimation : MonoBehaviour
{
	public AnimationCurve valueOverSeconds = new AnimationCurve();

	private float startTime = 0f;
	private float speed = 1f;

	public float DurationSeconds { get { return valueOverSeconds[valueOverSeconds.length - 1].time; } }

	protected float ElapsedSeconds { get { return (Time.time - startTime) * speed; } }

	public void Play()
	{
		enabled = true;
		startTime = Time.time;
		ApplyCurrentValue();
	}

	// Stretches the curve to last the given time.
	public void PlayOver(float seconds)
	{
		speed = DurationSeconds / seconds;
		Play();
	}

	public void Rewind()
	{
		enabled = false;
		ApplyAt(0f);
	}

	protected virtual void ApplyAt(float seconds)
	{
		float value = valueOverSeconds.Evaluate(seconds);
		ApplyValue(value);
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
		ApplyAt(ElapsedSeconds);
	}
}
