using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class LineRenderUpdatePoints : MonoBehaviour,IChangeActive
	{
		public Transform[] points;
		public LineRenderer line;
		private Vector3[] posArray;
		public List<DistanceAndTilingConfig> distanceAndTilingConfigs;
		private bool _active;

		private bool Active
		{
			get
			{
				return _active;
			}
			set
			{
				line.gameObject.SetActive(value);
				_active = value;
			}
		}
		private void Awake()
		{
			posArray = new Vector3[points.Length];
			line.positionCount = posArray.Length;
			UpdatePointToLine();
		}

		private void OnDisable()
		{
			_active = false;
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
			UpdatePointToLine();
			CheckAdjustTiling();
		}

		private void CheckAdjustTiling()
		{
			var totalDistance = CalculateTotalDistance(posArray);
			var matchConfig = SelectConfigBasedOnDistance(distanceAndTilingConfigs, totalDistance);
			SetLineRendererTiling(line, matchConfig.GetTilingActual(totalDistance));
		}

		public DistanceAndTilingConfig SelectConfigBasedOnDistance(List<DistanceAndTilingConfig> configs, float distance)
		{
			foreach (var config in configs)
			{
				if (distance <= config.maxDistance)
				{
					return config;
				}
			}
			// If none of the configs matches, return the config with the highest maxDistance:
			return configs[configs.Count - 1];
		}
		
		void SetLineRendererTiling(LineRenderer lineRenderer, Vector2 tiling)
		{
			MaterialPropertyBlock block = new MaterialPropertyBlock();
			lineRenderer.GetPropertyBlock(block);
			block.SetVector("_MainTex1_ST", new Vector4(tiling.x, tiling.y, 0, 0));
			lineRenderer.SetPropertyBlock(block);
		}
		public float CalculateTotalDistance(Vector3[] vecArray)
		{
			float totalDistance = 0;
			for (int i = 0; i < vecArray.Length - 1; i++)
			{
				totalDistance += Vector3.Distance(vecArray[i], vecArray[i + 1]);
			}
			return totalDistance;
		}
		private void UpdatePointToLine()
		{
			for (int i = 0; i < posArray.Length; i++)
			{
				posArray[i] = points[i].position;
			}
			line.SetPositions(posArray);
		}

		public void MakeActive()
		{
			Active = true;
		}
	}


	[System.Serializable]
	public class DistanceAndTilingConfig
	{
		public float maxDistance;
		public Vector2 tiling;

		public Vector2 GetTilingActual(float actualDistance)
		{
			return new Vector2(tiling.x * actualDistance / maxDistance, tiling.y);
		}
	}
}