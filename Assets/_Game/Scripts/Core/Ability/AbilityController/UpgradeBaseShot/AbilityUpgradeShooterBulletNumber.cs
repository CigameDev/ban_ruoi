using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShooterBulletNumber : AbilityUpgradeController<AbilityUpgradeShooterBulletNumber>
    {
        public ValueModified valueModified;
        private List<UbhBaseShot> _baseShots = new();
        private List<int> _originAmount;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _originAmount = new List<int>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if(!shot.isEnable) continue;
                    if (shot._ShotObj is IChangeBulletNumber cbnShot)
                    {
                        _originAmount.Add( cbnShot.GetCurrentBulletNum());
                        _baseShots.Add(shot._ShotObj);
                        cbnShot.UpdateBulletNum((int)valueModified.GetValue(cbnShot.GetCurrentBulletNum()));
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].UpdateBulletNum(_originAmount[i]);
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterBulletNumber)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }
}