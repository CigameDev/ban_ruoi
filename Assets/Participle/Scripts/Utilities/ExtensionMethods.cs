using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CogentWhir.Participle.Utilities {

	// Find a child by name starting at a particular transform in the hierarchy.
	// Will find the child at any hierarchy level below the start transform.
	/// @cond INTERNAL
	public static class TransformDeepChildExtension
	{
		//Breadth-first search
		public static Transform FindDeepChild(this Transform aParent, string aName)
		{
			var result = aParent.Find(aName);
			if (result != null)
				return result;
			foreach(Transform child in aParent)
			{
				result = child.FindDeepChild(aName);
				if (result != null)
					return result;
			}
			return null;
		}
	}
	/// @endcond
}
