using UnityEngine;

// The options are kept in PlayerPrefs, because changes to an asset are lost when a built game closes.
[CreateAssetMenu(fileName = "GameOptions", menuName = "Shapes/Game Options")]
public class GameOptions : ScriptableObject
{
	private const string MusicVolumeKey = "MusicVolume";
	private const string EffectsVolumeKey = "EffectsVolume";
	private const string VibrationKey = "Vibration";

	public float MusicVolume { get { return PlayerPrefs.GetFloat(MusicVolumeKey, 1f); } }
	public float EffectsVolume { get { return PlayerPrefs.GetFloat(EffectsVolumeKey, 1f); } }
	public bool IsVibrationOn { get { return PlayerPrefs.GetInt(VibrationKey, 1) == 1; } }

	// The methods below are called by the onValueChanged events of the options panel.
	public void SetMusicVolume(float volume)
	{
		PlayerPrefs.SetFloat(MusicVolumeKey, volume);
	}

	public void SetEffectsVolume(float volume)
	{
		PlayerPrefs.SetFloat(EffectsVolumeKey, volume);
	}

	public void SetVibration(bool isOn)
	{
		PlayerPrefs.SetInt(VibrationKey, isOn ? 1 : 0);
	}
}
