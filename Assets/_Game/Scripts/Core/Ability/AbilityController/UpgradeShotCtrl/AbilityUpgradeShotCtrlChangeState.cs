using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShotCtrlChangeState : AbilityUpgradeController<AbilityUpgradeShotCtrlChangeState>
    {
        public string state;
        public string stateExit;
        private List<UbhShotCtrl> _baseShots = new();
        private List<string> _originState;
        public bool useTrigger = false;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhShotCtrl>();
            _originState = new List<string>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                if (shotCtrl.stateMachine != null)
                {
                    _baseShots.Add(shotCtrl);
                    _originState.Add(shotCtrl.stateMachine.CurrentState);
                    if (useTrigger) shotCtrl.stateMachine.TriggerByLabel(state);
                    else
                    {
                        shotCtrl.stateMachine.ForceEnterState(state);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                var stateUse = string.IsNullOrWhiteSpace(stateExit)
                    ? (useTrigger ? state : _originState[i])
                    : stateExit;
                if (useTrigger) _baseShots[i].stateMachine.TriggerByLabel(stateUse);
                else
                {
                    _baseShots[i].stateMachine.ForceEnterState(stateUse);
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotCtrlChangeState)base.Clone();
            clone.state = state;
            clone.stateExit = stateExit;
            clone.useTrigger = useTrigger;
            return clone;
        }
    }
}