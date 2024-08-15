using System.Collections;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeAddBulletBehaviorStatsSo : AbilityUpgradeController<AbilityUpgradeAddBulletBehaviorStatsSo>,IDatabaseUpdate
	{
		public StatSO statSo;
		[SerializeReference]
		public IBulletBehavior bulletBehavior;
		private IBulletBehavior _addedBulletBehavior;
		public bool dbReload;
		protected override void DoUpgrade()
		{
			_addedBulletBehavior = bulletBehavior.Clone();
			statSo.AddBulletBehavior(_addedBulletBehavior);
		}

		protected override void DoDownGrade()
		{
			statSo.RemoveBulletBehavior(_addedBulletBehavior);
			_addedBulletBehavior = null;
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			if (_addedBulletBehavior != null)
			{
				statSo.RemoveBulletBehavior(_addedBulletBehavior);
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeAddBulletBehaviorStatsSo)base.Clone();
			clone.statSo = this.statSo;
			clone.bulletBehavior = this.bulletBehavior.Clone();
			return clone;
		}

		public object BuildUpgradeController(string[] configs)
		{
			// if (bulletBehavior == null || bulletBehavior is not IDatabaseUpdate databaseUpdate) return null;
			// var clone =  (AbilityUpgradeBulletBehavior)(Clone());
			// clone.priority = Convert.ToInt32(configs[2]);
			// clone.bulletBehavior = (IBulletBehavior)databaseUpdate.BuildUpgradeController(configs);
			return null;
		}

		public void DoUpdate(string[] infoConfigs)
		{
			(bulletBehavior as IDatabaseUpdate)?.DoUpdate(infoConfigs);
		}

		public void SetCanReload(bool canReload)
		{
			dbReload = canReload;
		}

		public bool IsCanReload()
		{
			return dbReload && (bulletBehavior == null ||
			                    (bulletBehavior is IDatabaseUpdate databaseUpdate && databaseUpdate.IsCanReload()));
		}

		public override string GetDescriptionDev()
		{
			return $"{base.GetDescriptionDev()}/{bulletBehavior?.GetType().Name}";
		}
	}
	
}