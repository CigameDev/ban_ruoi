using System.Collections;
using System.Collections.Generic;
using Ilumisoft.VisualStateMachine;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeChangeState : AbilityUpgradeController<AbilityUpgradeChangeState>
	{
		public string state;
		public string stateExit;
        public bool useTrigger = false;
		private string _originState;
		protected override void DoUpgrade()
		{
			if (_abilityRuntimeCtrl.stateMachine != null)
			{
				_originState = _abilityRuntimeCtrl.stateMachine.CurrentState;
				if (useTrigger) _abilityRuntimeCtrl.stateMachine.TriggerByLabel(state);
				else
				{
					_abilityRuntimeCtrl.stateMachine.ForceEnterState(state);
				}
			}
		}

		protected override void DoDownGrade()
		{
			if (_abilityRuntimeCtrl.stateMachine != null)
			{
				var stateUse = string.IsNullOrWhiteSpace(stateExit)
					? (useTrigger ? state : _originState)
					: stateExit;
				if (useTrigger) _abilityRuntimeCtrl.stateMachine.TriggerByLabel(stateUse);
				else
				{
					_abilityRuntimeCtrl.stateMachine.ForceEnterState(stateUse);
				}
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeChangeState)base.Clone();
			clone.state = state;
			clone.stateExit = stateExit;
			clone.useTrigger = useTrigger;
			return clone;
		}
	}
	
}