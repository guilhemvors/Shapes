public static class EqualWidthDigits
{
	// The width fits the widest Fredoka digit, and duospace halves it for the colon.
	public static string Format(string text)
	{
		return "<mspace=0.6em duospace=1>" + text + "</mspace>";
	}
}
