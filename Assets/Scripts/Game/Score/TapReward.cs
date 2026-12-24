[System.Serializable]
public class TapReward
{
	public ParticleEffect comboEffect = new ParticleEffect();
	public LitTapSound litTapSound = new LitTapSound();

	public void Begin()
	{
		comboEffect.Clear();
		litTapSound.Prepare();
	}
}
