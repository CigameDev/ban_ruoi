using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorInheritShooterScale: BaseBulletBehavior<BulletBehaviorInheritShooterScale>
	{
		
		protected override void OnActive()
		{
			var scaleShot = _bullet.SourceShot.transform.lossyScale;
			_bullet.transform.localScale = scaleShot;
		}

		protected override void OnDeActive()
		{
			_bullet.transform.localScale = Vector3.one;
		}

		public override IBulletBehavior Clone()
		{
			var clone = (BulletBehaviorInheritShooterScale)base.Clone();
			return clone;
		}
	}
	
}