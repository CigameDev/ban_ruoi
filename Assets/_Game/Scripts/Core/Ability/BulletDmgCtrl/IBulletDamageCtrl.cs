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
	public abstract class BaseBulletDamageCtrl<T> : IBulletDamageCtrl where T : BaseBulletDamageCtrl<T>, new()
	{
		protected UbhBullet _bullet;
		public virtual bool IsDmgOnImpact(IBulletTarget target)
		{
			return true;
		}

		public virtual bool IsCanHit(IBulletTarget damageCollider)
		{
			return true;
		}

		public virtual void OnActive(UbhBullet ubhBullet)
		{
			_bullet = ubhBullet;
		}

		public virtual void OnDeActive()
		{
			
		}

		public virtual IBulletDamageCtrl Clone()
		{
			var clone = new T();
			return clone;
		}
	}
	
}