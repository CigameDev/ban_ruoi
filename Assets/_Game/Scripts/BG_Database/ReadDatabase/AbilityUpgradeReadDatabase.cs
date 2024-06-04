using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
        fileName = "AbilityUpgradeReadDatabase.asset",
        menuName = "Database Load Data Handler/AbilityUpgradeReadDatabase",
        order = 120)]
    [System.Serializable]
    public class AbilityUpgradeReadDatabase : BaseReadDatabase
    {
        public Dictionary<string, IDatabaseUpdate> templateUpdates;

        public override void LoadData(object receiveData)
        {
            if (receiveData is not AbilityShooterConfig abilityShooterConfig) return;
            Debug.Log("Load Data Ability Upgrade Start");
            foreach (var abiConfig in abilityShooterConfig.abilityShooterInitConfigs)
            {
                var updateAbiInfo =
                    Bgdb_AbilityUpgrade.FindEntity(x => Convert.ToInt32(x.Bgdb_abiId) == abiConfig.idAbility);
                if (updateAbiInfo == null)
                {
                    Debug.Log(
                        $"Load Data Ability Upgrade [{abiConfig.abilityShooterController.prefabAbility?.name ?? abiConfig.idAbility.ToString()}] No Update");
                    continue;
                }

                Debug.Log(
                    $"Load Data Ability Upgrade [{abiConfig.abilityShooterController.prefabAbility?.name ?? abiConfig.idAbility.ToString()}] Start Upgrade");

                var defaultUpgrade = abiConfig.abilityShooterController.defaultUpgrades;
                defaultUpgrade.RemoveAll(x => x is IDatabaseUpdate);
                
                AddUpgrades(BuildStringConfigBaseDamage(updateAbiInfo.Bgdb_baseDamage), defaultUpgrade);
                AddUpgrades(BuildStringConfigBaseCooldown(updateAbiInfo.Bgdb_baseCooldown), defaultUpgrade);
                AddUpgrades(BuildStringConfigBaseBulletNumber(updateAbiInfo.Bgdb_baseNumber), defaultUpgrade);

                var level2Upgrade = abiConfig.abilityShooterController.FindUpgrade("1").upgradeControllers;
                AddUpgrades(updateAbiInfo.Bgdb_level2, level2Upgrade);
                
                var level4Upgrade = abiConfig.abilityShooterController.FindUpgrade("2").upgradeControllers;
                AddUpgrades(updateAbiInfo.Bgdb_level4, level4Upgrade);
                
                var evo1 = abiConfig.abilityShooterController.FindUpgrade("3").upgradeControllers;
                AddUpgrades(updateAbiInfo.Bgdb_evo1, evo1);
                
                var evo2 = abiConfig.abilityShooterController.FindUpgrade("4").upgradeControllers;
                AddUpgrades(updateAbiInfo.Bgdb_evo2, evo2);
                
                var evo3 = abiConfig.abilityShooterController.FindUpgrade("5").upgradeControllers;
                AddUpgrades(updateAbiInfo.Bgdb_evo3, evo3);
            }
        }

        private string BuildStringConfigBaseDamage(string bgdbBaseDamage)
        {
            if(string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"dmg;{bgdbBaseDamage};0;f";
        }
        
        private string BuildStringConfigBaseCooldown(string bgdbBaseDamage)
        {
            if(string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"cdmod;{bgdbBaseDamage};0;f";
        }
        
        private string BuildStringConfigBaseBulletNumber(string bgdbBaseDamage)
        {
            if(string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"num;{bgdbBaseDamage};0;f";
        }

        private void AddUpgrades(string bgdbBaseDamage, List<IAbilityUpgradeController> defaultUpgrade)
        {
            if(string.IsNullOrWhiteSpace(bgdbBaseDamage)) return;
            foreach (var configString in bgdbBaseDamage.Split("|"))
            {
                AddUpgrade(configString, defaultUpgrade);
            }
        }

        private void AddUpgrade(string configString, List<IAbilityUpgradeController> defaultUpgrade)
        {
            if(string.IsNullOrWhiteSpace(configString)) return;
            var infoConfigs = configString.Split(";");
            var keyUpgrade = infoConfigs[0].Trim().ToLower();
            if (templateUpdates.ContainsKey(keyUpgrade))
            {
                var newUpgrade = templateUpdates[keyUpgrade].BuildUpgradeController(infoConfigs);
                if (newUpgrade != null)
                {
                    defaultUpgrade.Add(newUpgrade);
                }
            }
            else
            {
                Debug.LogError($"Not Found template for upgrade with key {keyUpgrade}");
            }
        }

    }
}