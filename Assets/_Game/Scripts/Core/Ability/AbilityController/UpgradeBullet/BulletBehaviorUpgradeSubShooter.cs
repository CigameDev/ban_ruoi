using System.Collections;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorUpgradeSubShooter : BaseBulletBehavior<BulletBehaviorUpgradeSubShooter>,IDatabaseUpdate
	{
		[SerializeReference]
		public IUpgradeSubShooter upgradeSubShooter;

		public bool dbReload;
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
			clone.dbReload = dbReload;
			return clone;
		}

		public object BuildUpgradeController(string[] configs)
		{
			var clone = (BulletBehaviorUpgradeSubShooter)Clone();
			if (clone.upgradeSubShooter != null && clone.upgradeSubShooter is IDatabaseUpdate)
			{
				clone.upgradeSubShooter = (IUpgradeSubShooter)((IDatabaseUpdate)clone.upgradeSubShooter).BuildUpgradeController(configs);
			}
			return clone;
		}

		
		public bool IsCanReload()
		{
			return (upgradeSubShooter != null && upgradeSubShooter is IDatabaseUpdate databaseUpdate &&
			        databaseUpdate.IsCanReload() && dbReload);
		}

		public void DoUpdate(string[] infoConfigs)
		{
			(upgradeSubShooter as IDatabaseUpdate)?.DoUpdate(infoConfigs);
		}

		public void SetCanReload(bool canReload)
		{
			dbReload = canReload;
		}
	}


	public interface IUpgradeSubShooter
	{
		public void DoUpgrade(Transform root);
		public void DoDowngrade(Transform root);

		public IUpgradeSubShooter Clone();
	}
}