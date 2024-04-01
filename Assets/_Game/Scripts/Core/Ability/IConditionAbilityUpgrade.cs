using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IConditionAbilityUpgrade
    {
        public bool IsCanUpgrade(AbilityShooterRuntimeController abilityShooterRuntimeController);

        public IConditionAbilityUpgrade Clone();
    }

    [System.Serializable]
    public class MultiConditionAbilityUpgrade : IConditionAbilityUpgrade
    {
        public MultiConditionOperator evalOperator;
        [SerializeReference]
        public List<IConditionAbilityUpgrade> conditionAbilityUpgrades;

        public bool IsCanUpgrade(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            if (evalOperator == MultiConditionOperator.OR)
            {
                return conditionAbilityUpgrades.FirstOrDefault(x => x.IsCanUpgrade(abilityShooterRuntimeController)) !=
                       null;
            }
            else
            {
                return conditionAbilityUpgrades.FirstOrDefault(x => !x.IsCanUpgrade(abilityShooterRuntimeController)) == null;
            }
        }

        public IConditionAbilityUpgrade Clone()
        {
            return new MultiConditionAbilityUpgrade()
            {
                conditionAbilityUpgrades = conditionAbilityUpgrades.Select(x => x.Clone()).ToList()
            };
        }

        public enum MultiConditionOperator
        {
            AND,
            OR,
        }
    }

    [System.Serializable]
    public class RequiredAlreadyUpgradedSO : IConditionAbilityUpgrade
    {
        public AbilityUpgrade abilityUpgrade;
        public bool needExists = false;

        public bool IsCanUpgrade(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            foreach (var upgraded in abilityShooterRuntimeController.AbilityShooterController.AbilityUpgrades)
            {
                if (upgraded == abilityUpgrade)
                {
                    return needExists == true; //found ability upgrade should eval by need exists
                }
            }

            return needExists == false; //not found ability, return true if need exists false
        }

        public IConditionAbilityUpgrade Clone()
        {
            return new RequiredAlreadyUpgradedSO()
                { abilityUpgrade = abilityUpgrade, needExists = needExists };
        }
    }
    

    [System.Serializable]
    public class RequiredAlreadyUpgraded : IConditionAbilityUpgrade
    {
        public string idUpgradeRequired;
        public bool onlyNeedExists = false;

        public bool IsCanUpgrade(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            foreach (var upgraded in abilityShooterRuntimeController.AbilityUpgradeControllers)
            {
                if (upgraded is MarkAbilityUpgradeID mau && mau.upgradeID == idUpgradeRequired)
                {
                    return onlyNeedExists || mau.IsUpgrade;
                }
            }

            return false;
        }

        public IConditionAbilityUpgrade Clone()
        {
            return new RequiredAlreadyUpgraded()
                { idUpgradeRequired = idUpgradeRequired, onlyNeedExists = onlyNeedExists };
        }
    }
    
    [System.Serializable]
    public class RequiredUpgradeLevel : IConditionAbilityUpgrade
    {
        public int levelRequired;
        public CompareOperation compareOperation;

        public bool IsCanUpgrade(AbilityShooterRuntimeController abilityShooterRuntimeController)
        {
            var currentLevel = abilityShooterRuntimeController.AbilityShooterController.AbilityUpgrades.Count;
            switch (compareOperation)
            {
                case CompareOperation.LessThan:
                    return currentLevel < levelRequired;
                case CompareOperation.LessThanOrEqual:
                    return currentLevel <= levelRequired;
                case CompareOperation.Equal:
                    return currentLevel == levelRequired;
                case CompareOperation.GreaterThanOrEqual:
                    return currentLevel >= levelRequired;
                case CompareOperation.GreaterThan:
                    return currentLevel > levelRequired;
                default:
                    return false;
            }

            return false;
        }

        public IConditionAbilityUpgrade Clone()
        {
            return new RequiredUpgradeLevel()
            {
                levelRequired = levelRequired,
                compareOperation = compareOperation
            };
        }
    }

    [System.Serializable]
    public class MarkAbilityUpgradeID : AbilityUpgradeController<MarkAbilityUpgradeID>
    {
        public string upgradeID;
        public bool IsUpgrade { get; set; }

        protected override void DoUpgrade()
        {
            IsUpgrade = true;
        }

        protected override void DoDownGrade()
        {
            IsUpgrade = false;
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (MarkAbilityUpgradeID)base.Clone();
            clone.upgradeID = upgradeID;
            return clone;
        }
    }

    public enum CompareOperation
    {
        LessThan,
        LessThanOrEqual,
        Equal,
        GreaterThanOrEqual,
        GreaterThan 
    }
}