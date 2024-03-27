using System;
using System.Collections;
using System.Collections.Generic;
using Ara;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class AraTrailSetSpace : MonoBehaviour
	{
		public AraTrail araTrail;

		public AraTrail AraTrail
		{
			get
			{
				if (araTrail == null)
				{
					araTrail = GetComponent<AraTrail>();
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
				AraTrail.customSpace = find.transform;
			}
		}
		
	}
	
}