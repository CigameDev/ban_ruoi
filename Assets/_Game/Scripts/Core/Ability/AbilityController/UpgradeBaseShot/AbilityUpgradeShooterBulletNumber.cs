using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShooterBulletNumber : AbilityUpgradeController<AbilityUpgradeShooterBulletNumber>,IUpgradeSubShooter,IDatabaseUpdate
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

        
        #region read database

        public object BuildUpgradeController(string[] configs)
        {
            var newUpgrade = new AbilityUpgradeShooterBulletNumber();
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

        public void DoUpdate(string[] configs)
        {
            priority =  Convert.ToInt32(configs[2]);
            var modType = configs.Length > 3 ? LogicUtils.GetModType(configs[3]) : ModifiedType.PercentMulti;
            valueModified = new ValueModified()
            {
                priority = priority,
                modifiedType = modType,
                value = LogicUtils.GetValueByModType(configs[1], modType)
            };
        }

        public void SetCanReload(bool canReload)
        {
            //always reload
        }

        public bool IsCanReload()
        {
            return true;
        }

        public override string GetDescriptionDev()
        {
            return base.GetDescriptionDev() + $" {valueModified.modifiedType}";
        }
        #endregion
    }
}