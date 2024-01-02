using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(
        fileName = "AbilityShooterConfig.asset",
        menuName = "AbilityUpgrade/AbilityShooterConfig",
        order = 120)]
    public class AbilityShooterConfig : ScriptableObject
    {
        public List<AbilityShooterInitConfig> abilityShooterInitConfigs;

        public AbilityShooterInitConfig GetAbilityShooterByID(int idAbility)
        {
            return abilityShooterInitConfigs.FirstOrDefault(x => x.idAbility == idAbility);
        }
    }


    [System.Serializable]
    public class AbilityShooterInitConfig
    {
        public int idAbility;
        [SerializeReference] public AbilityShooterController abilityShooterController;
    }

    [System.Serializable]
    public class AbilityShooterController
    {
        #region runtime field

        [HideInInspector] public int idAbility;
        private GameObject _owner;
        private AbilityShooterRuntimeController _runtimeController;

        #endregion

        public GameObject prefabAbility;


        public List<AbilityUpgradeConfig> abilityUpgradeConfigs;

        public void UpgradeLevel()
        {
        }

        public void Init(GameObject owner)
        {
            this._owner = owner;
            var newPrefab = Object.Instantiate(prefabAbility, this._owner.transform);
            _runtimeController = newPrefab.GetComponent<AbilityShooterRuntimeController>();
            _runtimeController.Init(_owner);
        }

        public AbilityShooterController Clone()
        {
            var newInstance = new AbilityShooterController();
            newInstance.prefabAbility = this.prefabAbility;
            newInstance.abilityUpgradeConfigs = this.abilityUpgradeConfigs;
            return newInstance;
        }

        public AbilityUpgrade GetUpgradeLevel(int indexLevel, int upgradeOption = 0)
        {
            if (indexLevel >= 0 && abilityUpgradeConfigs.Count > indexLevel &&
                abilityUpgradeConfigs[indexLevel].abilityUpgradeOptions.Count > upgradeOption)
            {
                return abilityUpgradeConfigs[indexLevel].abilityUpgradeOptions[upgradeOption];
            }

            return null;
        }
    }
}