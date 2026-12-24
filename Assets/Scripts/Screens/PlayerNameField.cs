using TMPro;

[System.Serializable]
public class PlayerNameField
{
	public TMP_InputField inputField = null;

	private readonly RandomPlayerName randomPlayerName = new RandomPlayerName();
	private string prefilledName = string.Empty;

	public string PlayerName { get { return string.IsNullOrWhiteSpace(inputField.text) ? prefilledName : inputField.text; } }

	public void Prefill(string lastPlayerName)
	{
		prefilledName = string.IsNullOrEmpty(lastPlayerName) ? randomPlayerName.Pick() : lastPlayerName;
		inputField.SetTextWithoutNotify(prefilledName);
	}
}
