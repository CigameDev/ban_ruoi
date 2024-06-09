using System;
using System.Collections;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeAbilityDamage : AbilityUpgradeController<AbilityUpgradeAbilityDamage>,IDatabaseUpdate
	{
		public ValueModified valueModified;
		private CharacterStatComponentAgent _statsHolder;

		protected override void DoUpgrade()
		{
			// var mod = valueModified.Clone();
			// mod.owner = this;
			// _abilityRuntimeCtrl.AddDamageModified(mod);
			_statsHolder = LogicUtils.AddBuffStat(_abilityRuntimeCtrl.gameObject, valueModified, StatType.damage, this);
		}

		protected override void DoDownGrade()
		{
			// _abilityRuntimeCtrl.RemoveDamageModified(this);
			if (_statsHolder != null)
			{
				_statsHolder.RemoveStatModified(this);
			}
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeAbilityDamage)base.Clone();
			clone.valueModified = this.valueModified.Clone();
			return clone;
		}

		#region read database

		public object BuildUpgradeController(string[] configs)
		{
			var newUpgrade = new AbilityUpgradeAbilityDamage();
			newUpgrade.priority = Convert.ToInt32(configs[2]);
			var modType = configs.Length > 3 ? LogicUtils.GetModType(configs[3]) : ModifiedType.PercentMulti;
			newUpgrade.valueModified = new ValueModified()
			{
				priority = newUpgrade.priority,
				modifiedType = modType,
				value = LogicUtils.GetValueByModType(configs[1], modType)
			};
			return newUpgrade;
		}

		public bool IsCanReload()
		{
			return true;
		}

		public void DoUpdate(string[] infoConfigs)
		{
			Debug.LogError($"{GetType().Name} not support update upgrade");
		}

		public void SetCanReload(bool canReload)
		{
			//always can reload
		}

		public override string GetDescriptionDev()
		{
			return base.GetDescriptionDev() + $" {valueModified.modifiedType}";
		}

		#endregion
	}
	
}