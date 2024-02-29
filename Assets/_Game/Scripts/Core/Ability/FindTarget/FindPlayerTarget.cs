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
		public bool GetCurrentTarget(out Vector3 target)
		{
			target = _memoryTarget;
			return true;
		}

		public bool GetTarget(out Vector3 target,Transform requestOwner)
		{
			target = PlaneController.Instance.transform.position;
			_memoryTarget = target;
			return true;
		}

		public bool GetTargetTransform(out Transform targetTransform,Transform requestOwner, List<Transform> excludeList = null)
		{
			targetTransform = PlaneController.Instance.transform;
			_memoryTargetTransform = targetTransform;
			return true;
		}

		public ISupplyPosition GetLockOn(Transform requestOwner,bool reValidTarget = false)
		{
			if (reValidTarget)
			{
				GetTargetTransform(out _,requestOwner);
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