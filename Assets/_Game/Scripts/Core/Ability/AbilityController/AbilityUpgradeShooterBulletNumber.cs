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
            private List<int> _changeAmount;
    
            protected override void DoUpgrade()
            {
                _baseShots = new List<UbhBaseShot>();
                _changeAmount = new List<int>();
                foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
                {
                    foreach (var shot in shotCtrl._ShotList)
                    {
                        _changeAmount.Add((int)valueModified.GetValue(shot._ShotObj._BulletNum) - shot._ShotObj._BulletNum);
                        _baseShots.Add(shot._ShotObj);
                        shot._ShotObj._BulletNum += _changeAmount[^1];
                        if (shot._ShotObj is UbhNwayShot wNwayShot)
                        {
                            wNwayShot._WayNum = shot._ShotObj._BulletNum;
                        }
                    }
                }
            }
    
            protected override void DoDownGrade()
            {
                for (int i = 0; i < _baseShots.Count; i++)
                {
                    _baseShots[i]._BulletNum -= _changeAmount[i];
                    if (_baseShots[i] is ENwayShot wNwayShot)
                    {
                        wNwayShot._WayNum = _baseShots[i]._BulletNum;
                    }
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