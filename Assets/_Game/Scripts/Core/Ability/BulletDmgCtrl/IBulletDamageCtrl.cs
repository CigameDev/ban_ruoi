using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IBulletDamageCtrl
	{
		bool IsDmgOnImpact(IBulletTarget target);
		bool IsCanHit(IBulletTarget damageCollider);
		void OnActive(UbhBullet ubhBullet);
		void OnDeActive();
	}
	public abstract class BaseBulletDamageCtrl<T> : IBulletDamageCtrl where T : BaseBulletMoveCtrl<T>, new()
	{
		protected UbhBullet _bullet;
		public bool IsDmgOnImpact(IBulletTarget target)
		{
			return true;
		}

		public bool IsCanHit(IBulletTarget damageCollider)
		{
			return true;
		}

		public void OnActive(UbhBullet ubhBullet)
		{
			_bullet = ubhBullet;
		}

		public void OnDeActive()
		{
			
		}
	}
	
}