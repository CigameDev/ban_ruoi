using System;
using System.Collections;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeAbilityStats : AbilityUpgradeController<AbilityUpgradeAbilityStats>, IDatabaseUpdate
    {
        public ValueModified valueModified;
        public StatType statType;
        private CharacterStatComponentAgent _statsHolder;

        protected override void DoUpgrade()
        {
            // var mod = valueModified.Clone();
            // mod.owner = this;
            // _abilityRuntimeCtrl.AddDamageModified(mod);
            _statsHolder = LogicUtils.AddBuffStat(_abilityRuntimeCtrl.gameObject, valueModified, statType, this);
        }

        protected override void DoDownGrade()
        {
            // _abilityRuntimeCtrl.RemoveDamageModified(this);
            if (_statsHolder != null)
            {
                _statsHolder.RemoveStatModified(this);
            }
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeAbilityStats)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.statType = statType;
            return clone;
        }

        #region read database

        public object BuildUpgradeController(string[] configs)
        {
            var priorityValue = Convert.ToInt32(configs[2]);
            var modTypeValue = configs[3];
            var valueInput = configs[1];
            var statTypeValue = configs[0];
            
            var newUpgrade = new AbilityUpgradeAbilityStats();
            newUpgrade.priority = priorityValue;
            var modType = configs.Length > 3 ? LogicUtils.GetModType(modTypeValue) : ModifiedType.PercentMulti;
            if (LogicUtils.EnumUtils.TryConvertStringToEnum(statTypeValue, out StatType statType))
            {
                newUpgrade.statType = statType;
            }
            else
            {
                Debug.LogError("Cannot convert string to StatType");
            }
            newUpgrade.valueModified = new ValueModified()
            {
                priority = newUpgrade.priority,
                modifiedType = modType,
                value = LogicUtils.GetValueByModType(valueInput, modType)
            };
            return newUpgrade;
        }

        public bool IsCanReload()
        {
            return true;
        }

        public void DoUpdate(string[] infoConfigs)
        {
            Debug.LogError($"{GetType().Name} not support update upgrade");
        }

        public void SetCanReload(bool canReload)
        {
            //always can reload
        }

        public override string GetDescriptionDev()
        {
            return base.GetDescriptionDev() + $"{statType} {valueModified.modifiedType}";
        }

        #endregion
    }
}