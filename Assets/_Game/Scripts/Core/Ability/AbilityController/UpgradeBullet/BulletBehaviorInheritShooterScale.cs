using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorInheritShooterScale: BaseBulletBehavior<BulletBehaviorInheritShooterScale>
	{
		public float ratio = 1f;
		protected override void OnActive()
		{
			var scaleShot = _bullet.SourceShot.transform.lossyScale;
			_bullet.transform.localScale = scaleShot * ratio;
		}

		protected override void OnDeActive()
		{
			_bullet.transform.localScale = Vector3.one;
		}

		public override IBulletBehavior Clone()
		{
			var clone = (BulletBehaviorInheritShooterScale)base.Clone();
			clone.ratio = ratio;
			return clone;
		}
	}
	
}