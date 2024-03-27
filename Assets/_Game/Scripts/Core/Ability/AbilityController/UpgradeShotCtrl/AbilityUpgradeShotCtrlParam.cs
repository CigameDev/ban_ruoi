using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShotCtrlParam : AbilityUpgradeController<AbilityUpgradeShotCtrlParam>
    {
        public ValueModified valueModified;
        public ShotCtrlParam targetParam = ShotCtrlParam.DelayShot;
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
                    float originValue = 0f;
                    bool isModify = true;
                    switch (targetParam)
                    {
                        case ShotCtrlParam.DelayShot:
                            originValue = shot._AfterDelay;
                            shot._AfterDelay = valueModified.GetValue(originValue);
                            break;
                        case ShotCtrlParam.ConditionRate:
                            if (shot._ShotObj is ConditionShooter conditionShooter)
                            {
                                originValue = conditionShooter.rate;
                                conditionShooter.rate = valueModified.GetValue(originValue);
                            }
                            break;
                        case ShotCtrlParam.AutoRelease:
                            originValue = shot._ShotObj._AutoReleaseTime;
                            shot._ShotObj._AutoReleaseTime = valueModified.GetValue(originValue);
                            break;
                        default:
                            isModify = false;
                            break;
                    }

                    if (isModify)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shot._ShotObj);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    var indexShot = _baseShots.FindIndex(x => x == shot._ShotObj);
                    if (indexShot > -1)
                    {
                        switch (targetParam)
                        {
                            case ShotCtrlParam.DelayShot:
                                shot._AfterDelay = _originValue[indexShot];
                                break;
                            case ShotCtrlParam.ConditionRate:
                                if (shot._ShotObj is ConditionShooter conditionShooter)
                                {
                                    conditionShooter.rate = _originValue[indexShot];
                                }

                                break;
                            case ShotCtrlParam.AutoRelease:
                                shot._ShotObj._AutoReleaseTime = _originValue[indexShot];
                                break;
                            default:
                                break;
                        }
                        _baseShots.RemoveAt(indexShot);
                        _originValue.RemoveAt(indexShot);
                    }
                    else
                    {
                        Debug.LogError("Should found shot");
                    }

                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotCtrlParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.targetParam = this.targetParam;
            return clone;
        }

        public enum ShotCtrlParam
        {
            DelayShot,
            ConditionRate,
            AutoRelease //should not use
        }
    }


}