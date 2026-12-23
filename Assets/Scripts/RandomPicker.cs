using System.Collections.Generic;
using UnityEngine;

public static class RandomPicker
{
	public static T Pick<T>(List<T> items)
	{
		int index = Random.Range(0, items.Count);
		return items[index];
	}
}
