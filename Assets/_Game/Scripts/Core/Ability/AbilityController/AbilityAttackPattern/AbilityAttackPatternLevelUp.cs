using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{

	[System.Serializable]
	public class AbilityAttackPatternLevelUp : AbilityUpgradeController<AbilityAttackPatternLevelUp>
	{
		private AbilityAttackPatternController _abilityAttackPatternController;
		public int levelAmount;
		public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
		{
			_abilityAttackPatternController =  (abilityShooterRuntimeController as BaseAbilityAttackPatternController)?.atkParternController;
		}

		protected override void DoUpgrade()
		{
			if(_abilityAttackPatternController) 
			{
				_abilityAttackPatternController?.IncreaseLevel(levelAmount);
				_abilityAttackPatternController.Refresh();
			}
		}

		protected override void DoDownGrade()
		{
			if (_abilityAttackPatternController)
			{
				_abilityAttackPatternController?.DecreaseLevel(levelAmount);
				_abilityAttackPatternController.Refresh();
			}
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone =  (AbilityAttackPatternLevelUp)base.Clone();
			clone.levelAmount = levelAmount;
			return clone;
		}
	}
	
}