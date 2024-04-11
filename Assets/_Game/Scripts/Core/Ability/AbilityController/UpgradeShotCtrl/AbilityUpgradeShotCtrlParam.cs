using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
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
        public bool IsSelectShotCtrlDelayParam => targetParam == ShotCtrlParam.DelayShot;

        [ShowIf("@IsSelectShotCtrlDelayParam")]
        public bool applyShotCtrlDelayAllShot;

        public List<int> lstIndexShotApply = new List<int>();

        protected override void DoUpgrade()
        {
            _baseShots = new List<UbhBaseShot>();
            _originValue = new List<float>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                int countShot = 1;
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (lstIndexShotApply.Count > 0 && !lstIndexShotApply.Contains(countShot - 1))
                    {
                        countShot++;
                        continue;
                    }

                    float originValue = 0f;
                    bool isModify = true;
                    switch (targetParam)
                    {
                        case ShotCtrlParam.DelayShot:
                            if (applyShotCtrlDelayAllShot)
                            {
                                originValue = shot._AfterDelay;
                                shot._AfterDelay = valueModified.GetValue(originValue);
                            }
                            else
                            {
                                originValue = shot._AfterDelay;
                                if (countShot == shotCtrl._ShotList.Count)
                                {
                                    var fullCd = shotCtrl.CalculateFullCooldown();
                                    shot._AfterDelay += valueModified.GetValue(fullCd) - fullCd; //apply change to last
#if UNITY_EDITOR
                                    if (shot._AfterDelay <= 0)
                                    {
                                        Debug.LogError("After Changed After Delay time less or equal zero");
                                    }
#endif
                                }
                                else
                                {
                                    //nothing changed
                                }
                            }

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
                        case ShotCtrlParam.IsEnable:
                            originValue = shot.isEnable?1f:0f;
                            shot.isEnable = valueModified.GetValue(originValue) != 0 ? true:false;
                            break;
                        default:
                            isModify = false;
                            break;
                    }

                    countShot++;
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
                int countShot = 1;
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (lstIndexShotApply.Count > 0 && !lstIndexShotApply.Contains(countShot - 1))
                    {
                        continue;
                    }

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

                    countShot++;
                }
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotCtrlParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.targetParam = this.targetParam;
            clone.applyShotCtrlDelayAllShot = this.applyShotCtrlDelayAllShot;
            clone.lstIndexShotApply = this.lstIndexShotApply;
            return clone;
        }

        public enum ShotCtrlParam
        {
            DelayShot,
            ConditionRate,
            AutoRelease, //should not use
            IsEnable
        }
    }
}