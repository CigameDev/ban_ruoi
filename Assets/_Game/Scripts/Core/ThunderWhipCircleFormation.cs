using System;
using System.Collections;
using System.Collections.Generic;
using DigitalRuby.ThunderAndLightning;
using Game02ToolEditor;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class ThunderWhipCircleFormation : MonoBehaviour
	{
		public Transform holder;
		public Transform whipStart;
		public Transform whipEnd;

		public int numberPointExtra = 0;

		public float radius;
		public List<Transform> generateTrans;
		public LightningSplineScript lightningSplineScript;

		private void Awake()
		{
			SetupsPoint();
		}

		public void SetupsPoint()
		{
			if (generateTrans != null && generateTrans.Count > 0)
			{
				for (int i = generateTrans.Count - 1; i >= 0; i--)
				{
				}
			}

			for (int i = holder.childCount - 1; i >= 0; i--)
			{
				var c = holder.GetChild(i);
				if (c != whipStart && c != whipEnd)
				{
					if (Application.isPlaying)
					{
						Destroy(c.gameObject);
					}
					else
					{
						DestroyImmediate(c.gameObject);
					}
				}
			}

			generateTrans = new List<Transform>();
			for (int i = 0; i < numberPointExtra; i++)
			{
				GameObject obj = new GameObject($"Point{i}");
				obj.transform.SetParent(holder);
				generateTrans.Add(obj.transform);
			}

			ArrangeFormation();

			if (lightningSplineScript != null)
			{
				lightningSplineScript.LightningPath.Clear();
				lightningSplineScript.LightningPath.Add(whipStart.gameObject);
				foreach (var g in generateTrans)
				{
					lightningSplineScript.LightningPath.Add(g.gameObject);
				}
				lightningSplineScript.LightningPath.Add(whipEnd.gameObject);
			}
		}

		private void ArrangeFormation()
		{
			float angelSegment = 360f / (1 + numberPointExtra);
			whipStart.transform.localPosition = Vector3.up * radius;
			whipEnd.transform.localPosition = Vector3.up * radius;

			for (int i = 0; i < generateTrans.Count; i++)
			{
				generateTrans[i].transform.localPosition =  Quaternion.Euler(0, 0, - (i+1) * angelSegment) * Vector3.up * radius;
			}
		}
	}
	
}