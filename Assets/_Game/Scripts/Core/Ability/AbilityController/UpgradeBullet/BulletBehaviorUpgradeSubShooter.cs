using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorUpgradeSubShooter : BaseBulletBehavior<BulletBehaviorUpgradeSubShooter>
	{
		[SerializeReference]
		public IUpgradeSubShooter upgradeSubShooter;
		protected override void OnActive()
		{
			upgradeSubShooter.DoUpgrade(_bullet.transform);
		}

		protected override void OnDeActive()
		{
			upgradeSubShooter.DoDowngrade(_bullet.transform);
		}

		public override IBulletBehavior Clone()
		{
			var clone = (BulletBehaviorUpgradeSubShooter)base.Clone();
			clone.upgradeSubShooter = upgradeSubShooter.Clone();
			return clone;
		}
	}


	public interface IUpgradeSubShooter
	{
		public void DoUpgrade(Transform root);
		public void DoDowngrade(Transform root);

		public IUpgradeSubShooter Clone();
	}
}