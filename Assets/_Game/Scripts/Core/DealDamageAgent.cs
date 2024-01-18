using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class DealDamageAgent : MonoBehaviour,IBulletDealDamage, IDamager
	{
		public UbhBullet bullet;

		public void HitTarget(IBulletTarget bulletTarget)
		{
			bullet.HitTarget(bulletTarget);
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			bullet?.OnTriggerExit2D(other);
		}

    
		public CharacterStatComponent GetOwner()
		{
			return bullet?.owner;
		}

		public void SetOwner(CharacterStatComponent characterStatComponent)
		{
			Debug.LogError("Deal Damage agent should not set owner");
		}
	}
	
}