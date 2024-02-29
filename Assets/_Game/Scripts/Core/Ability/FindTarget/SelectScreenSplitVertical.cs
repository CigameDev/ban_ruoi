using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class SelectScreenSplitVertical : IFindTarget
	{
		private bool _isFound;
		public float splitNumber;
		public int splitIndex;
		private Vector3 _memoryTarget;
		public Vector3 GetTarget()
		{
			var camSize = Camera.main.orthographicSize;
			var dimHeightHalf = camSize;
			var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
			var posY = 0;
			var dimWidth = 2 * dimWidthHalf;
			var splitWidth = dimWidth / splitNumber;
			Debug.Log($"dimWidth {splitWidth} {dimWidth}");
			_memoryTarget = new Vector3(
				splitWidth * (-1* Mathf.FloorToInt(splitNumber/2) + splitIndex),
				posY,
				0f
			);
			_isFound = true;
			return _memoryTarget;
		}

		public bool GetCurrentTarget(out Vector3 target)
		{
			target = _memoryTarget;
			return _isFound;
		}

		public bool GetTarget(out Vector3 target, Transform requestOwner)
		{
			target = GetTarget();
			return true;
		}


		public bool GetTargetTransform(out Transform targetTransform, Transform requestOwner, List<Transform> excludeList = null)
		{
			Debug.LogWarning("SimpleSelectTarget not support Get Target Transform");
			targetTransform = null;
			return false;
		}

		public ISupplyPosition GetLockOn(Transform requestOwner, bool reValidTarget = false)
		{
			if (reValidTarget)
			{
				GetTarget();
			}
			return new SupplyPositionPoint() { point = _memoryTarget };
		}

		public IFindTarget Clone()
		{
			var clone = new SelectScreenSplitVertical()
			{
			
			};
			clone.splitNumber = this.splitNumber;
			clone.splitIndex = this.splitIndex;
			return clone;
		}
	}

}