using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class KeepRotationAndZ : MonoBehaviour
	{
		public Vector3 targetRotation;
		public bool isWorldRotation;
		private void LateUpdate()
		{
			if (isWorldRotation)
			{
				transform.rotation = Quaternion.Euler(targetRotation);
			}
			else
			{
				transform.localRotation = Quaternion.Euler(targetRotation);
			}
			transform.localPosition = transform.localPosition.MMSetZ(0);
		}
	}
	
}