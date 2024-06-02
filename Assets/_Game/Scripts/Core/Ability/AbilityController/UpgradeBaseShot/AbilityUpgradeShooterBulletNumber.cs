using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShooterBulletNumber : AbilityUpgradeController<AbilityUpgradeShooterBulletNumber>,IUpgradeSubShooter
    {
        public ValueModified valueModified;
        private List<UbhBaseShot> _baseShots = new();
        private List<int> _originAmount;

        protected override void DoUpgrade()
        {
            UpgradeShooters(_abilityRuntimeCtrl._shotControllers.SelectMany(x => x._ShotList).Where(x => x.isEnable).Select(x => x._ShotObj));
            // _baseShots = new List<UbhBaseShot>();
            // _originAmount = new List<int>();
            // foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            // {
            //     foreach (var shot in shotCtrl._ShotList)
            //     {
            //         if(!shot.isEnable) continue;
            //         if (shot._ShotObj is IChangeBulletNumber cbnShot)
            //         {
            //             _originAmount.Add( cbnShot.GetCurrentBulletNum());
            //             _baseShots.Add(shot._ShotObj);
            //             cbnShot.UpdateBulletNum((int)valueModified.GetValue(cbnShot.GetCurrentBulletNum()));
            //         }
            //     }
            // }
        }

        private void UpgradeShooters(IEnumerable<UbhBaseShot> baseShots)
        {
            _baseShots = new List<UbhBaseShot>();
            _originAmount = new List<int>();
            foreach (var shot in baseShots)
            {
                if (shot is IChangeBulletNumber cbnShot)
                {
                    _originAmount.Add( cbnShot.GetCurrentBulletNum());
                    _baseShots.Add(shot);
                    cbnShot.UpdateBulletNum((int)valueModified.GetValue(cbnShot.GetCurrentBulletNum()));
                    Debug.Log($"Upgrade bullet num {_originAmount[^1]} => {cbnShot.GetCurrentBulletNum()}");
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


        public void DoUpgrade(Transform root)
        {
            UpgradeShooters(root.GetComponentsInChildren<UbhBaseShot>());
        }

        public void DoDowngrade(Transform root)
        {
            DoDownGrade();
        }

        IUpgradeSubShooter IUpgradeSubShooter.Clone()
        {
            return (IUpgradeSubShooter)Clone();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterBulletNumber)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }
}