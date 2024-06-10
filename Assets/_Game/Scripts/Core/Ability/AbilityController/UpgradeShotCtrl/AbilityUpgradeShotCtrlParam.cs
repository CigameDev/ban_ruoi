using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShotCtrlParam : AbilityUpgradeController<AbilityUpgradeShotCtrlParam>, IDatabaseUpdate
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

                    var saveShot = shot._ShotObj;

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
                            else if (countShot == 1)
                            {
                                originValue = shotCtrl.expectCooldown;
                                shotCtrl.expectCooldown = valueModified.GetValue(originValue);
                                saveShot = shot._ShotObj;
                                /*var lastShot = shotCtrl._ShotList.LastOrDefault(x =>
                                    x.isEnable || x.contributeTimeShot || x.contributeTimeTotal);
                                if (lastShot != null)
                                {
                                    saveShot = lastShot._ShotObj;
                                    originValue = lastShot._AfterDelay;
                                    var fullCd = shotCtrl.CalculateFullCooldown();
                                    lastShot._AfterDelay += valueModified.GetValue(fullCd) - fullCd; //apply change to last
                                    if (lastShot._AfterDelay <= 0)
                                    {
                                        Debug.LogError("After Changed After Delay time less or equal zero");
                                        Debug.Break();
                                    }
                                }
                                else
                                {
                                    Debug.LogError($"Not found shot valid {LogicUtils.GetGameObjectPath(shotCtrl.gameObject)}");
                                }*/
                            }
                            else
                            {
                                isModify = false;
                                //nothing changed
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
                            originValue = shot.isEnable ? 1f : 0f;
                            shot.isEnable = valueModified.GetValue(originValue) != 0 ? true : false;
                            break;
                        default:
                            isModify = false;
                            break;
                    }

                    countShot++;
                    if (isModify)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(saveShot);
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
                    // if (lstIndexShotApply.Count > 0 && !lstIndexShotApply.Contains(countShot - 1))
                    // {
                    //     continue;    
                    // }

                    var indexShot = _baseShots.FindIndex(x => x == shot._ShotObj);
                    if (indexShot > -1)
                    {
                        switch (targetParam)
                        {
                            case ShotCtrlParam.DelayShot:
                                if (applyShotCtrlDelayAllShot)
                                {
                                    shot._AfterDelay = _originValue[indexShot];
                                }
                                else
                                {
                                    shotCtrl.expectCooldown = _originValue[indexShot];
                                }

                                // if (shot._AfterDelay == 0)
                                // {
                                //     Debug.LogError($"Change delay {LogicUtils.GetGameObjectPath(shotCtrl.gameObject)} {shot._AfterDelay} to {_originValue[indexShot]}");
                                //     Debug.Break();
                                // }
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
                            case ShotCtrlParam.IsEnable:
                                shot.isEnable = _originValue[indexShot] != 0 ? true : false;
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        // Debug.LogError("Should found shot");
                    }

                    countShot++;
                }
            }

            _baseShots.Clear();
            _originValue.Clear();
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

        #region read database

        public object BuildUpgradeController(string[] configs)
        {
            var newUpgrade = new AbilityUpgradeShotCtrlParam();
            switch (configs[0])
            {
                case "rate":
                    newUpgrade.targetParam = ShotCtrlParam.ConditionRate;
                    break;
                default:
                    newUpgrade.targetParam = ShotCtrlParam.DelayShot;
                    break;
            }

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

        
        public void DoUpdate(string[] infoConfigs)
        {
            Debug.LogError($"{GetType().Name} not support update upgrade");
        }

        public void SetCanReload(bool canReload)
        {
            //only depend logic
        }

        public bool IsCanReload()
        {
            return targetParam == ShotCtrlParam.DelayShot || targetParam == ShotCtrlParam.ConditionRate;
        }
        
        
		public override string GetDescriptionDev()
		{
			return base.GetDescriptionDev() + $" {valueModified.modifiedType}";
		}

        #endregion
    }
}