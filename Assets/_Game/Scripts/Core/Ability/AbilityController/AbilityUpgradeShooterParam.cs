using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class AbilityUpgradeShooterParam : AbilityUpgradeController<AbilityUpgradeShooterParam>
    {
        public ValueModified valueModified;
        public ShooterParam shooterParam;
        private List<UbhBaseShot> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    bool valid = true;
                    float originValue = 0f;
                    switch (shooterParam)
                    {
                        case ShooterParam.ThunderDuration:
                            if (shot._ShotObj is ThunderShooter thunderShooter)
                            {
                                originValue = thunderShooter.duration;
                                thunderShooter.duration = valueModified.GetValue(originValue);
                            }

                            break;
                        default:
                            valid = false;
                            break;
                    }

                    if (valid)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shot._ShotObj);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                switch (shooterParam)
                {
                    case ShooterParam.ThunderDuration:
                        ((ThunderShooter)_baseShots[i]).duration = _originValue[i];
                        break;
                    default:
                        return;
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.shooterParam = this.shooterParam;
            return clone;
        }

        public enum ShooterParam
        {
            ThunderDuration
        }
    }
	
}