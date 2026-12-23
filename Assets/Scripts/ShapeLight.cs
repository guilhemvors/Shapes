using UnityEngine;

[System.Serializable]
public class ShapeLight
{
	public TileAppearance appearance = new TileAppearance();

	private TileState state = TileState.Unlit;
	private float stateEndTime = 0f;

	public bool IsUnlit { get { return state == TileState.Unlit; } }
	public bool IsLit { get { return state == TileState.Lit; } }
	public bool HasExpired { get { return !IsUnlit && Time.time >= stateEndTime; } }
	public bool IsMissed { get { return IsLit && HasExpired; } }

	public void TurnOn(Color color, float duration)
	{
		appearance.ShowLit(color);
		EnterState(TileState.Lit, duration);
	}

	public void BlinkBeforeExpiry(float blinkSeconds)
	{
		float remainingSeconds = stateEndTime - Time.time;
		if (IsLit && remainingSeconds < blinkSeconds)
		{
			appearance.ShowBlink(remainingSeconds / blinkSeconds);
		}
	}

	public void Press(float duration)
	{
		appearance.ShowPressed();
		EnterState(TileState.Pressed, duration);
	}

	public void TurnOff()
	{
		appearance.ShowUnlit();
		EnterState(TileState.Unlit, 0f);
	}

	private void EnterState(TileState newState, float duration)
	{
		state = newState;
		stateEndTime = Time.time + duration;
	}
}
