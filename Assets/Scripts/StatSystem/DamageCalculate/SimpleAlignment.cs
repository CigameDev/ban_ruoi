using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Alignment.asset", menuName = "Game02/Simple Alignment", order = 1)]
public class SimpleAlignment : ScriptableObject, IAlignmentProvider
{
	public bool isBullet;
	/// <summary>
	/// A collection of other alignment objects that we can harm
	/// </summary>
	public List<SimpleAlignment> opponents;

	/// <summary>
	/// Gets whether the given alignment is in our known list of opponents
	/// </summary>
	public bool CanHarm(IAlignmentProvider other)
	{
		if (other == null)
		{
			return false;
		}

		var otherAlignment = other as SimpleAlignment;

		return otherAlignment != null && opponents.Contains(otherAlignment);
	}
}
