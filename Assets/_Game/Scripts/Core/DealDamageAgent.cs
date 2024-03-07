using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class DealDamageAgent : MonoBehaviour,IBulletDealDamage, IDamager
	{
		public UbhBullet bullet;
		
		private void OnTriggerEnter2D(Collider2D other)
		{
		}

		public void HitTarget(IBulletTarget bulletTarget)
		{
			bullet.HitTarget(bulletTarget);
		}

		public bool IsDmgOnImpact(IBulletTarget bulletTarget)
		{
			return bullet.IsDmgOnImpact(bulletTarget);
		}

		public void HitTargetBefore(IBulletTarget bulletTarget)
		{
			bullet.HitTargetBefore(bulletTarget);
		}

		public bool IsCanHit(IBulletTarget bulletTarget)
		{
			return bullet.IsCanHit(bulletTarget);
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
		public void Recycle()
		{
			Recycle(false);
		}
		public void Recycle(bool force)
		{
			bullet?.Recycle(force);
		}
	}
	
}