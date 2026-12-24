using System.Collections.Generic;

public class RandomPlayerName
{
	private readonly List<string> colorNames = new List<string> { "Red", "Orange", "Yellow", "Green", "Blue", "Purple", "Pink", "Teal", "Gold", "Silver" };
	private readonly List<string> shapeNames = new List<string> { "Circle", "Square", "Triangle", "Rectangle", "Star", "Heart", "Oval", "Diamond" };

	public string Pick()
	{
		return RandomPicker.Pick(colorNames) + " " + RandomPicker.Pick(shapeNames);
	}
}
