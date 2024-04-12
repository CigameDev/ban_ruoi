using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletDamageClosest : BaseBulletDamageCtrl<BulletDamageClosest>
	{
		public Transform anchorTrans;
		
		public override bool IsDmgOnImpact(IBulletTarget target)
		{
			IBulletTarget closestTarget = null;
			float distance = 9999;
			foreach (var t in _bullet._memoryBulletTargets)
			{
				var checkDistance = ((MonoBehaviour)t).transform.position - anchorTrans.position;
				if (distance > checkDistance.magnitude)
				{
					closestTarget = t;
					distance = checkDistance.magnitude;
				}
			}

			if (closestTarget == target)
			{
				return true;
			}

			return false;
		}
	}
	
}