using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.Utilities;
using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class AbilityUpgradeShotParam : AbilityUpgradeController<AbilityUpgradeShotParam>,IDatabaseUpdate
    {
        public ValueModified valueModified;
        public ShotParam shotParam;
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
                    var shotObj = shot._ShotObj;
                    bool valid = true;
                    float originValue = 0f;
                    switch (shotParam)
                    {
                        case ShotParam.ThunderDuration:
                            if (shotObj is ThunderShooter thunderShooter)
                            {
                                originValue = thunderShooter.duration;
                                thunderShooter.duration = valueModified.GetValue(originValue);
                            }
                            break;
                        case ShotParam.BulletSpeed:
                            originValue = shotObj._BulletSpeed;
                            shotObj._BulletSpeed = valueModified.GetValue(originValue);
                            break;
                        default:
                            valid = false;
                            break;
                    }

                    if (valid)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shot._ShotObj);
                        shot._ShotObj.gameObject.GetComponents<IUpdateData>().ForEach(x => x.UpdateData());
                        // foreach (var updateData in shot._ShotObj.GetComponentsInChildren<IUpdateData>())
                        // {
                        //     updateData.UpdateData();
                        // }
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                var shot = _baseShots[i];
                var originValue = _originValue[i];
                
                switch (shotParam)
                {
                    case ShotParam.ThunderDuration:
                        ((ThunderShooter)shot).duration = originValue;
                        break;
                    case ShotParam.BulletSpeed:
                        shot._BulletSpeed = originValue;
                        break;
                    default:
                        return;
                }
                shot.gameObject.GetComponents<IUpdateData>().ForEach(x => x.UpdateData());
                
                // foreach (var updateData in shot.GetComponentsInChildren<IUpdateData>())
                // {
                //     updateData.UpdateData();
                // }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.shotParam = this.shotParam;
            return clone;
        }

        public enum ShotParam
        {
            ThunderDuration,
            BulletSpeed,
        }

        public object BuildUpgradeController(string[] configs)
        {
            var clone = (AbilityUpgradeShotParam)Clone();
            clone.shotParam = ShotParam.BulletSpeed;
            if (clone.valueModified == null) clone.valueModified = new ValueModified();
            clone.valueModified.priority =  clone.priority;
            clone.priority  = Convert.ToInt32(configs[2]);
            clone.valueModified.modifiedType = LogicUtils.GetModType(configs[3]);
            clone.valueModified.value =
                LogicUtils.GetValueByModType(configs[2], clone.valueModified.modifiedType);
            return clone;
        }

        public bool IsCanReload()
        {
            return shotParam == ShotParam.BulletSpeed;
        }

        public void DoUpdate(string[] infoConfigs)
        {
            Debug.LogError("AbilityUpgradeShotParam not support update");
        }

        public void SetCanReload(bool canReload)
        {
        }
    }
	
}