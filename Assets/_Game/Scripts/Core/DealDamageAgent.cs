using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class DealDamageAgent : MonoBehaviour,IBulletDealDamage
	{
		public UbhBullet bullet;
		public bool isTest = false;

		private void OnDisable()
		{
			if (isTest)
			{
				Debug.Log("DealDamageAgent Disabled");
			}
		}

		public void HitTarget(IBulletTarget bulletTarget)
		{
			bullet.HitTarget(bulletTarget);
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			bullet?.OnTriggerExit2D(other);
		}
	}
	
}