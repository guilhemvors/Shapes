[System.Serializable]
public class TapEffects
{
	public ParticleEffect comboEffect = new ParticleEffect();
	public TapSounds sounds = new TapSounds();

	public void Begin()
	{
		comboEffect.Clear();
		sounds.Prepare();
	}
}
