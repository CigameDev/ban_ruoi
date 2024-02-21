using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeChangeState : AbilityUpgradeController<AbilityUpgradeChangeState>
	{
		public string state;
		private string _originState;

		protected override void DoUpgrade()
		{
			if (_abilityRuntimeCtrl.stateMachine != null)
			{
				_originState = _abilityRuntimeCtrl.stateMachine.CurrentState;
				_abilityRuntimeCtrl.stateMachine.ForceEnterState(state);
			}
		}

		protected override void DoDownGrade()
		{
			if (_abilityRuntimeCtrl.stateMachine != null)
			{
				_abilityRuntimeCtrl.stateMachine.ForceEnterState(_originState);
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeChangeState)base.Clone();
			clone.state = state;
			return clone;
		}
	}
	
}