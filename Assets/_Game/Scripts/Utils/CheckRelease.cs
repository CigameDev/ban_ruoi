using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
	
	public class CheckRelease : MonoBehaviour
	{
		public UnityEvent OnReleaseDetect;

		private void Awake()
		{
			#if RELEASE
			OnReleaseDetect?.Invoke();
			#endif
		}
	}
	
}