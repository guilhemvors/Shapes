using UnityEngine;
using UnityEngine.UI;

// Redraws its mesh each frame, and is enabled only while the effect is visible.
[RequireComponent(typeof(CanvasRenderer))]
public abstract class EffectGraphic : Graphic
{
	private float startTime = 0f;

	protected abstract float DurationSeconds { get; }

	protected float ElapsedSeconds { get { return Time.time - startTime; } }

	public void Clear()
	{
		enabled = false;
	}

	protected void Restart()
	{
		startTime = Time.time;
		enabled = true;
	}

	private void Update()
	{
		SetVerticesDirty();
		enabled = ElapsedSeconds < DurationSeconds;
	}
}
