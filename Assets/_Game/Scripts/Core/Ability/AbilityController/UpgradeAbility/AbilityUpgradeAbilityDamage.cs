using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeAbilityDamage : AbilityUpgradeController<AbilityUpgradeAbilityDamage>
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
	}
	
}