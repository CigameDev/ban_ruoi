using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class SimpleSelectTarget : IFindTarget
	{
		public bool targetPlayer;
		public bool targetFullScreen;
		private Vector3 _memoryTarget;
		public Vector3 GetTarget()
		{
			var camSize = Camera.main.orthographicSize;
			var dimHeightHalf = camSize;
			var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
			var randomY = Random.Range(0f, dimHeightHalf);
			if (targetPlayer)
			{
				if(PlaneController.Instance != null && PlaneController.Instance.transform.position.y <= 0) {
					randomY = Random.Range(-dimHeightHalf, 0f);
				} else if(PlaneController.Instance != null && PlaneController.Instance.transform.position.y > 0)
                {
					randomY = Random.Range(0f, dimHeightHalf);
				}
			}
            if (targetFullScreen) randomY = Random.Range(-dimHeightHalf, dimHeightHalf);
			_memoryTarget = new Vector3(
				Random.Range(-dimWidthHalf, dimWidthHalf),
				randomY,
				0f
			);
			return _memoryTarget;
		}

		public bool GetTarget(out Vector3 target,Transform requestOwner)
		{
			target = GetTarget();
			return true;
		}


		public bool GetTargetTransform(out Transform targetTransform,Transform requestOwner, List<Transform> excludeList = null)
		{
			Debug.LogWarning("SimpleSelectTarget not support Get Target Transform");
			targetTransform = null;
			return false;
		}

		public ISupplyPosition GetLockOn(Transform requestOwner,bool reValidTarget = false)
		{
			if (reValidTarget)
			{
				GetTarget();
			}
			return new SupplyPositionPoint() { point = _memoryTarget };
		}

		public IFindTarget Clone()
		{
			return new SimpleSelectTarget()
			{
				
			};
		}
	}
	
}