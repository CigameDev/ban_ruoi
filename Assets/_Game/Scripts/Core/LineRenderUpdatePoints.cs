using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class LineRenderUpdatePoints : MonoBehaviour
	{
		public Transform[] points;
		public LineRenderer line;
		private Vector3[] posArray;

		private void Awake()
		{
			posArray = new Vector3[points.Length];
			line.positionCount = posArray.Length;
			UpdatePointToLine();
		}

		private void Update()
		{
			UpdatePointToLine();
		}

		private void UpdatePointToLine()
		{
			for (int i = 0; i < posArray.Length; i++)
			{
				posArray[i] = points[i].position;
			}
			line.SetPositions(posArray);
		}
	}
	
}