using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class SimpleRotate : MonoBehaviour
	{
		public Vector3 rotateSpd;

		public float rotateX
		{
			get => rotateSpd.x;
			set => rotateSpd.x = value;
		}
		
		public float rotateY
		{
			get => rotateSpd.y;
			set => rotateSpd.y = value;
		}
		
		public float rotateZ
		{
			get => rotateSpd.z;
			set => rotateSpd.z = value;
		}
		private void FixedUpdate()
		{
			transform.rotation = transform.rotation * Quaternion.Euler(rotateSpd * Time.fixedDeltaTime);
		}
	}
	
}