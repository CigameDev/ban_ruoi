using System.Collections;
using System.Collections.Generic;
using SpaceShip.Utils;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class SpriteTrailSetSpace : MonoBehaviour
	{
		public SpriteTrail araTrail;

		public SpriteTrail SpriteTrail
		{
			get
			{
				if (araTrail == null)
				{
					araTrail = GetComponent<SpriteTrail>();
				}

				return araTrail;
			}
		}
		public Transform startTransLooking;
		public int level;

		private void OnEnable()
		{
			UpdateCustomSpace();
		}

		public void UpdateCustomSpace()
		{
			if(!enabled) return;
			var find = startTransLooking;
			
			for (int i = 0; i < level; i++)
			{
				if (find != null)
				{
					find = find.parent;
				}
			}

			if (find != null)
			{
				SpriteTrail.customSpace = find.transform;
			}
		}
	}
	
}