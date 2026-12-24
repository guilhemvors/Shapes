using UnityEngine;

public class OptionsPanel : MonoBehaviour
{
	public GameOptions options = null;
	public OptionsControls controls = new OptionsControls();

	private void OnEnable()
	{
		controls.musicSlider.SetValueWithoutNotify(options.MusicVolume);
		controls.effectsSlider.SetValueWithoutNotify(options.EffectsVolume);
		controls.vibrationSwitch.SetIsOnWithoutNotify(options.IsVibrationOn);
	}

	private void OnDisable()
	{
		PlayerPrefs.Save();
	}
}
