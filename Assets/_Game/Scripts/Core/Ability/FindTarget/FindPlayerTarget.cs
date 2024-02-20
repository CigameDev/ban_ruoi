using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class FindPlayerTarget : IFindTarget
	{
		private Vector3 _memoryTarget;
		private Transform _memoryTargetTransform;
		public bool GetTarget(out Vector3 target)
		{
			target = PlaneController.Instance.transform.position;
			_memoryTarget = target;
			return true;
		}

		public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
		{
			targetTransform = PlaneController.Instance.transform;
			_memoryTargetTransform = targetTransform;
			return true;
		}

		public ISupplyPosition GetLockOn(bool reValidTarget = false)
		{
			if (reValidTarget)
			{
				GetTargetTransform(out _);
			}

			return new SupplyPositionTransform() { target = _memoryTargetTransform };
		}

		public IFindTarget Clone()
		{
			return new FindPlayerTarget()
			{
			};
		}
	}
	
}