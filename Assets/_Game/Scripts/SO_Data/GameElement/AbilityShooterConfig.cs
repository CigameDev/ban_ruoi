using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using SpaceShip.BG_Database;
using UnityEditor;
#endif
using SpaceShip.Core;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(
        fileName = "AbilityShooterConfig.asset",
        menuName = "AbilityUpgrade/AbilityShooterConfig",
        order = 120)]
    public class AbilityShooterConfig : ScriptableObject
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "@Label")]
        public List<AbilityShooterItem> abilityShooterInitConfigs;

        public AbilityShooterItem GetAbilityShooterByID(int idAbility)
        {
            return abilityShooterInitConfigs.FirstOrDefault(x => x.idAbility == idAbility);
        }
#if UNITY_EDITOR
        [SerializeReference] public BaseReadDatabase readDatabaseHandle;

        [Button]
        private void LoadData()
        {
            readDatabaseHandle?.LoadData(this);
        }

        public string folderPath = "Assets/_Game/DataSO/GameItems/Ability";
        [Button]
        private void GenerateAbilityShooterConfig()
        {
            int countUnUse = 0;
            foreach (var abi in abilityShooterInitConfigs)
            {
                var newAbiItem = ScriptableObject.CreateInstance<AbilityShooterItem>();
                newAbiItem.idAbility = abi.idAbility;
                if (abi.idAbility <= 0)
                {
                    newAbiItem.ID = $"abi_{countUnUse++}_unuse";
                }
                else
                {
                    newAbiItem.ID = $"abi_{abi.idAbility}";
                }
                newAbiItem.abilityShooterController = SerializationUtility.CreateCopy(abi.abilityShooterController) as AbilityShooterController;
                var path = $"{folderPath}/{newAbiItem.ID}.asset";
                if (!File.Exists(path))
                {
                    AssetDatabase.CreateAsset(newAbiItem, path);
                    AssetDatabase.SaveAssets();
                }
            }
            AssetDatabase.Refresh();
        }
#endif
    }


    /*[System.Serializable]
    public class AbilityShooterInitConfig
    {
        public string Label => abilityShooterController?.prefabAbility != null
            ? (idAbility + " " + abilityShooterController.prefabAbility.name)
            : "Undefined";

        public int idAbility;
        [SerializeReference] public AbilityShooterController abilityShooterController;
    }*/

    [System.Serializable]
    public class AbilityShooterController
    {
        #region runtime field

        [HideInInspector] public int idAbility;
        private IAbilityOwner _owner;
        private GameObject _abilityGO;
        private AbilityShooterRuntimeController _runtimeController;
        public AbilityShooterRuntimeController RuntimeController => _runtimeController;
        private List<IAbilityUpgradeController> _abilityUpgradeControllers = new();

        [SerializeReference]
        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<IAbilityUpgradeController> defaultUpgrades;

        private List<AbilityUpgrade> _abilityUpgrades = new();
        public List<AbilityUpgrade> AbilityUpgrades => _abilityUpgrades;

        #endregion

        public GameObject prefabAbility;


        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "@Label")]
        public List<AbilityUpgradeConfig> abilityUpgradeConfigs;


        public void UpgradeLevel(AbilityUpgrade upgrade)
        {
#if UNITY_EDITOR
            if (_abilityUpgrades != null)
            {
                if (_abilityUpgrades.IndexOf(upgrade) >= 0)
                {
                    EditorUtility.DisplayDialog("Duplicate upgrade ability!", "error", "OK");
                }
            }
#endif
            _abilityUpgrades.Add(upgrade);
            if (upgrade?.upgradeControllers == null || upgrade.upgradeControllers.Count == 0)
            {
                Refresh(); //some condition update required check add upgrade
                return;
            }

            foreach (var u in upgrade.upgradeControllers)
            {
                var newUpgradeController = u.Clone();
                _abilityUpgradeControllers.Add(newUpgradeController);
                newUpgradeController.Init(_runtimeController);
                _runtimeController.Add(newUpgradeController);
            }
        }

        public void Init(IAbilityOwner owner)
        {
            this._owner = owner;
            _abilityGO = Object.Instantiate(prefabAbility, this._owner.GetTransformHolder());
            _runtimeController = _abilityGO.GetComponent<AbilityShooterRuntimeController>();
            _runtimeController.AbilityShooterController = this;
            _runtimeController.Init(owner);
            _runtimeController.RefreshUpdateDataList();
            foreach (var u in defaultUpgrades)
            {
                var newUpgradeController = u.Clone();
                _abilityUpgradeControllers.Add(newUpgradeController);
                newUpgradeController.Init(_runtimeController);
                _runtimeController.Add(newUpgradeController);
            }
        }

        public void Destroy()
        {
            if (_abilityGO != null)
            {
                Object.Destroy(_abilityGO);
            }
        }

        public AbilityShooterController Clone()
        {
            var newInstance = new AbilityShooterController();
            newInstance.prefabAbility = this.prefabAbility;
            newInstance.abilityUpgradeConfigs = this.abilityUpgradeConfigs;
            newInstance.defaultUpgrades = this.defaultUpgrades.Select(x => x.Clone()).ToList();
            return newInstance;
        }

        public AbilityUpgrade GetUpgradeLevel(int indexLevel, string upgradeId = "")
        {
            if (indexLevel >= 0 && abilityUpgradeConfigs.Count > indexLevel)
            {
                if (string.IsNullOrWhiteSpace(upgradeId))
                {
                    return abilityUpgradeConfigs[indexLevel].abilityUpgradeOptions.First();
                }

                return abilityUpgradeConfigs[indexLevel].abilityUpgradeOptions.FirstOrDefault(x => x.id == upgradeId);
            }

            return null;
        }

        public List<AbilityUpgrade> GetAllUpgradeLevel(int indexLevel)
        {
            if (indexLevel >= 0 && abilityUpgradeConfigs.Count > indexLevel)
            {
                return abilityUpgradeConfigs[indexLevel].abilityUpgradeOptions;
            }

            return null;
        }

        public void Refresh()
        {
            _runtimeController.Refresh();
        }

        public AbilityUpgrade FindUpgrade(string upgradeId)
        {
            return abilityUpgradeConfigs.SelectMany(x => x.abilityUpgradeOptions)
                .FirstOrDefault(x => x.id == upgradeId);
        }

        public int GetMaxUpgradeLevel()
        {
            return abilityUpgradeConfigs.Count;
        }


        #region debug log

        [Button]
        private void GetLogUpgradeAbilityAsList()
        {
            StringBuilder logUpgrade = new StringBuilder();

            var abiConfig = this;
            var defaultUpgrade = abiConfig.defaultUpgrades;
            var soUpgradeLeve2 = abiConfig.FindUpgrade("1");
            var soUpgradeLeve4 = abiConfig.FindUpgrade("2");
            var soUpgradeEvo1 = abiConfig.FindUpgrade("3");
            var soUpgradeEvo2 = abiConfig.FindUpgrade("4");
            var soUpgradeEvo3 = abiConfig.FindUpgrade("5");
            var soUpgradeFinal = abiConfig.FindUpgrade("6");
            var newList = defaultUpgrade.Select(x => new { lst = "default", elem = x }).ToList();
            newList.AddRange(soUpgradeLeve2.upgradeControllers.Select(x => new { lst = "level2", elem = x }).ToList());
            newList.AddRange(soUpgradeLeve4.upgradeControllers.Select(x => new { lst = "level4", elem = x }).ToList());
            newList.AddRange(soUpgradeEvo1.upgradeControllers.Select(x => new { lst = "evo1", elem = x }).ToList());
            newList.AddRange(soUpgradeEvo2.upgradeControllers.Select(x => new { lst = "evo2", elem = x }).ToList());
            newList.AddRange(soUpgradeEvo3.upgradeControllers.Select(x => new { lst = "evo3", elem = x }).ToList());
            newList.AddRange(soUpgradeFinal.upgradeControllers.Select(x => new { lst = "final", elem = x }).ToList());
            newList = newList.OrderBy(x => x.elem.GetPriority()).ToList();
            foreach (var u in newList)
            {
                logUpgrade.Append($"\r\n\t{u.lst} - {u.elem.GetDescriptionDev()} : {u.elem.GetPriority()}");
            }
            Debug.Log(logUpgrade.ToString());
        }

        [Button]
        private void GetLogUpgradeAbility()
        {
            StringBuilder logUpgrade = new StringBuilder();

            var abiConfig = this;
            var defaultUpgrade = abiConfig.defaultUpgrades;
            GetLogUpgrade(logUpgrade, "Default", defaultUpgrade);
            var soUpgradeLeve2 = abiConfig.FindUpgrade("1");
            GetLogUpgrade(logUpgrade, "Level2", soUpgradeLeve2.upgradeControllers);
            var soUpgradeLeve4 = abiConfig.FindUpgrade("2");
            GetLogUpgrade(logUpgrade, "Level 4", soUpgradeLeve4.upgradeControllers);
            var soUpgradeEvo1 = abiConfig.FindUpgrade("3");
            GetLogUpgrade(logUpgrade, "Evo 1", soUpgradeEvo1.upgradeControllers);
            var soUpgradeEvo2 = abiConfig.FindUpgrade("4");
            GetLogUpgrade(logUpgrade, "Evo 2", soUpgradeEvo2.upgradeControllers);
            var soUpgradeEvo3 = abiConfig.FindUpgrade("5");
            GetLogUpgrade(logUpgrade, "Evo 3", soUpgradeEvo3.upgradeControllers);
            var soUpgradeFinal = abiConfig.FindUpgrade("6");
            GetLogUpgrade(logUpgrade, "Final", soUpgradeFinal.upgradeControllers);
            Debug.Log(logUpgrade.ToString());
        }

        private void GetLogUpgrade(StringBuilder stringBuilder, string nameUpgrade,
            List<IAbilityUpgradeController> defaultUpgrade)
        {
            stringBuilder.Append($"\r\nUpgrade {nameUpgrade}:");
            foreach (var u in defaultUpgrade)
            {
                stringBuilder.Append($"\r\n\t{u.GetDescriptionDev()}:{u.GetPriority()}");
            }
        }

        #endregion
    }

    public interface IAbilityOwner
    {
        Transform GetTransformHolder();
        CharacterStatComponent GetCharacterStats();
    }
}