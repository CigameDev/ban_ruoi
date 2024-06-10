using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeAddSubController : AbilityUpgradeController<AbilityUpgradeAddSubController>
	{
		[SerializeReference] public IAbilitySubController subController;

		public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
		{
			base.Init(abilityShooterRuntimeController);
			subController.Init(abilityShooterRuntimeController);
		}

		protected override void DoUpgrade()
		{
			subController.Active();
		}

		protected override void DoDownGrade()
		{
			subController.DeActive();
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeAddSubController)base.Clone();
			clone.subController = this.subController.Clone();
			return clone;
		}

		public override string GetDescriptionDev()
		{
			return $"{base.GetDescriptionDev()}/{subController?.GetType().Name}";
		}
		
	}
}