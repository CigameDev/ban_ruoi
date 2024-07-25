using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Doozy.Runtime.Colors.Models;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
        fileName = "AbilityUpgradeReadDatabase.asset",
        menuName = "Database Load Data Handler/AbilityUpgradeReadDatabase",
        order = 120)]
    [System.Serializable]
    public class AbilityUpgradeReadDatabase : BaseReadDatabase, IDatabaseLoad
    {
        [BoxGroup("Active Ability")] public Dictionary<string, IRewriteConfig> dictRewrite;
        [BoxGroup("Active Ability")] public Dictionary<string, IDatabaseUpdate> configParses;

        public override void LoadData(object receiveData)
        {
            if (receiveData is not AbilityShooterConfig abilityShooterConfig) return;
            Debug.Log("Load Data Ability Upgrade Start");
            foreach (var abiConfig in abilityShooterConfig.abilityShooterInitConfigs)
            {
                var updateAbiInfo =
                    Bgdb_AbilityUpgrade.FindEntity(x =>
                        x.Bgdb_isSync && Convert.ToInt32(x.Bgdb_abiId) == abiConfig.idAbility);
                if (updateAbiInfo == null)
                {
                    // Debug.Log(
                    //     $"Load Data Ability Upgrade [{abiConfig.abilityShooterController.prefabAbility?.name ?? abiConfig.idAbility.ToString()}] No Update");
                    continue;
                }

                Debug.Log(
                    $"Load Data Ability Upgrade <color=green>[{abiConfig.abilityShooterController.prefabAbility?.name ?? abiConfig.idAbility.ToString()}]</color> Start Upgrade");

                var defaultUpgrade = abiConfig.abilityShooterController.defaultUpgrades;


                ClearBeforeLoad(defaultUpgrade);
                AddUpgrades(BuildStringConfigBaseDamage(updateAbiInfo.Bgdb_baseDamage), defaultUpgrade);
                AddUpgrades(BuildStringConfigBaseCooldown(updateAbiInfo.Bgdb_baseCooldown), defaultUpgrade);
                AddUpgrades(BuildStringConfigBaseBulletNumber(updateAbiInfo.Bgdb_baseNumber), defaultUpgrade);
                AddUpgrades(updateAbiInfo.Bgdb_defaultUpgrade, defaultUpgrade);

                var soUpgradeLeve2 = abiConfig.abilityShooterController.FindUpgrade("1");
                var soUpgradeLeve4 = abiConfig.abilityShooterController.FindUpgrade("2");
                var soUpgradeEvo1 = abiConfig.abilityShooterController.FindUpgrade("3");
                var soUpgradeEvo2 = abiConfig.abilityShooterController.FindUpgrade("4");
                var soUpgradeEvo3 = abiConfig.abilityShooterController.FindUpgrade("5");
                var soUpgradeFinal = abiConfig.abilityShooterController.FindUpgrade("6");
                EditorUtility.SetDirty(soUpgradeLeve2);
                EditorUtility.SetDirty(soUpgradeLeve4);
                EditorUtility.SetDirty(soUpgradeEvo1);
                EditorUtility.SetDirty(soUpgradeEvo2);
                EditorUtility.SetDirty(soUpgradeEvo3);
                EditorUtility.SetDirty(soUpgradeFinal);

                var level2Upgrade = soUpgradeLeve2.upgradeControllers;
                ClearBeforeLoad(level2Upgrade);
                AddUpgrades(updateAbiInfo.Bgdb_level2, level2Upgrade);

                var level4Upgrade = soUpgradeLeve4.upgradeControllers;
                ClearBeforeLoad(level4Upgrade);
                AddUpgrades(updateAbiInfo.Bgdb_level4, level4Upgrade);

                var evo1 = soUpgradeEvo1.upgradeControllers;
                ClearBeforeLoad(evo1);
                AddUpgrades(updateAbiInfo.Bgdb_evo1, evo1);

                var evo2 = soUpgradeEvo2.upgradeControllers;
                ClearBeforeLoad(evo2);
                AddUpgrades(updateAbiInfo.Bgdb_evo2, evo2);

                var evo3 = soUpgradeEvo3.upgradeControllers;
                ClearBeforeLoad(evo3);
                AddUpgrades(updateAbiInfo.Bgdb_evo3, evo3);

                var final = soUpgradeFinal.upgradeControllers;
                ClearBeforeLoad(final);
                AddUpgrades(updateAbiInfo.Bgdb_final, final);
            }

            EditorUtility.SetDirty(abilityShooterConfig);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
        }

        private void ClearBeforeLoad(List<IAbilityUpgradeController> defaultUpgrade)
        {
            defaultUpgrade.RemoveAll(x =>
                x is IDatabaseUpdate databaseUpdate && databaseUpdate.IsCanReload() &&
                string.IsNullOrWhiteSpace(x.GetIdentity()));
        }

        private string BuildStringConfigBaseDamage(string bgdbBaseDamage)
        {
            if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"dmg;{bgdbBaseDamage};0;perMulti";
        }

        private string BuildStringConfigBaseCooldown(string bgdbBaseDamage)
        {
            if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"cd;{bgdbBaseDamage};400;f";
        }

        private string BuildStringConfigBaseBulletNumber(string bgdbBaseDamage)
        {
            if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
            return $"num;{bgdbBaseDamage};300;f";
        }

        private void AddUpgrades(string bgdbBaseDamage, List<IAbilityUpgradeController> defaultUpgrade)
        {
            if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return;
            foreach (var configString in bgdbBaseDamage.Split("|"))
            {
                AddUpgrade(configString, defaultUpgrade);
            }
        }

        private void AddUpgrade(string configString, List<IAbilityUpgradeController> defaultUpgrade)
        {
            if (string.IsNullOrWhiteSpace(configString)) return;
            var infoConfigs = configString.Split(";");
            var keyUpgrade = infoConfigs[0].Trim().ToLower();
            if (dictRewrite.ContainsKey(keyUpgrade))
            {
                var rewrite = dictRewrite[keyUpgrade];
                configString = rewrite.DoRewrite(infoConfigs);
                infoConfigs = configString.Split(";");
                keyUpgrade = infoConfigs[0].Trim().ToLower();
            }

            if (configParses.ContainsKey(keyUpgrade))
            {
                var parse = configParses[keyUpgrade];
                var newUpgrade = parse.BuildUpgradeController(infoConfigs);
                if (newUpgrade != null && newUpgrade is IAbilityUpgradeController abilityUpgradeController)
                {
                    (abilityUpgradeController as IDatabaseUpdate)?.SetCanReload(true);
                    defaultUpgrade.Add(abilityUpgradeController);
                }
            }
            else if (keyUpgrade.IndexOf("u_") == 0) //update exists upgrade
            {
                var idUpdate = keyUpgrade.Replace("u_", "");
                var targetUpdate = defaultUpgrade.FirstOrDefault(x => x.GetIdentity() == idUpdate);
                if (targetUpdate == null)
                {
                    Debug.LogError($"Not found upgrade {idUpdate} to Update");
                }

                (targetUpdate as IDatabaseUpdate)?.DoUpdate(infoConfigs);
            }
            else
            {
                Debug.LogError($"Not Found template for upgrade with key {keyUpgrade}");
            }
        }

        [BoxGroup("Active Ability")] public AbilityShooterConfig abilityShooterConfig;

        [BoxGroup("Active Ability")]
        [Button]
        private void LoadDatabaseAbilityTarget()
        {
            if (abilityShooterConfig == null)
            {
                EditorUtility.DisplayDialog("No Target Set", "Field [abilityUpgradeConfig] is empty", "OK");
                return;
            }

            LoadData(abilityShooterConfig);
        }

        #region load database ability passive

        [BoxGroup("Passive Ability")] public ListAbilities listAbilitiesTarget;

        [BoxGroup("Passive Ability")]
        [Button]
        private void LoadPassiveAbility()
        {
            if (listAbilitiesTarget == null)
            {
                EditorUtility.DisplayDialog("No Target Set", "Field [listAbilitiesTarget] is empty", "OK");
                return;
            }

            Dictionary<int, Bgdb_PassiveAbility> dictDataStats = new Dictionary<int, Bgdb_PassiveAbility>();
            var data = Bgdb_PassiveAbility.FindEntities(x => x.Bgdb_inGame_ID != 0);
            foreach (var d in data)
            {
                dictDataStats.Add(d.Bgdb_inGame_ID, d);
            }

            Bgdb_PassiveAbility passiveAbility = null;
            foreach (var abilityItem in listAbilitiesTarget.listAbilities)
            {
                if (dictDataStats.TryGetValue(abilityItem.id, out passiveAbility) &&
                    abilityItem.abilityEffect != null &&
                    abilityItem.abilityEffect is IConfigValueIncrease configValueIncrease &&
                    configValueIncrease.IsCanConfig())
                {
                    abilityItem.name = passiveAbility.Bgdb_name;
                    configValueIncrease.StartValue = passiveAbility.Bgdb_baseValue;
                    configValueIncrease.IncreaseValue = passiveAbility.Bgdb_IncreasePerLevel;
                    abilityItem.passiveMatchingWithAttackIds = string.IsNullOrWhiteSpace(passiveAbility.Bgdb_Synergy)
                        ? new int[0]
                        : passiveAbility.Bgdb_Synergy.Split(',').Select(x => Convert.ToInt32(x)).ToArray();
                    configValueIncrease.MarkSave();
                    EditorUtility.SetDirty(listAbilitiesTarget);
                }
            }

            EditorUtility.SetDirty(listAbilitiesTarget);
            AssetDatabase.SaveAssets();
        }

        [BoxGroup("Passive Ability")]
        [Button]
        private void ExportDatabaseAbility()
        {
            Dictionary<int, Bgdb_PassiveAbility> dictDataStats = new Dictionary<int, Bgdb_PassiveAbility>();
            var data = Bgdb_PassiveAbility.FindEntities(x => x.Bgdb_inGame_ID != 0);
            foreach (var d in data)
            {
                dictDataStats.Add(d.Bgdb_inGame_ID, d);
            }

            foreach (var abilityItem in listAbilitiesTarget.listAbilities)
            {
                var configEffect = abilityItem.abilityEffect as IConfigValueIncrease;
                if (abilityItem.id <= 0 || (configEffect == null) || !configEffect.IsCanConfig()) continue;
                Bgdb_PassiveAbility entityEdit = null;
                if (dictDataStats.ContainsKey(abilityItem.id))
                {
                    entityEdit = dictDataStats[abilityItem.id];
                }
                else
                {
                    entityEdit = Bgdb_PassiveAbility.NewEntity();
                }

                entityEdit.Bgdb_inGame_ID = abilityItem.id;
                entityEdit.Name = abilityItem.name;

                entityEdit.Bgdb_baseValue = configEffect.StartValue;
                entityEdit.Bgdb_IncreasePerLevel = configEffect.IncreaseValue;
                entityEdit.Bgdb_Synergy = String.Join(",", abilityItem.passiveMatchingWithAttackIds);
            }
        }

        #endregion

        public List<string> GetFeatures()
        {
            return new List<string>()
            {
                "AbilityUpgrade", "AbilityPassive"
            };
        }

        public List<string> GetDesFeatures()
        {
            return new List<string>()
            {
                "AbilityUpgrade", "AbilityPassive"
            };
        }

        public void LoadDatabase(string feature)
        {
            #region UNITY_EDITOR

            switch (feature)
            {
                case "AbilityUpgrade":
                    LoadDatabaseAbilityTarget();
                    break;
                case "AbilityPassive":
                    LoadPassiveAbility();
                    break;
                default: break;
            }

            #endregion
        }
    }

    [System.Serializable]
    public class ParseDatabaseConfig
    {
        [SerializeReference] public IDatabaseUpdate templateUpdate;
        [SerializeReference] public IRewriteConfig rewriteConfig;
    }

    public interface IRewriteConfig
    {
        public string DoRewrite(string[] sources);
    }

    [System.Serializable]
    public class RewriteStringFormat : IRewriteConfig
    {
        public string templateFormat;
        public string[] defaultValue;

        private string[] GetParams(string[] sources)
        {
            string pattern = @"\{(\d+)\}";
            MatchCollection matches = Regex.Matches(templateFormat, pattern);
            int max = 0;
            foreach (Match match in matches)
            {
                int number = Int32.Parse(match.Groups[1].Value);
                if (number > max)
                {
                    max = number;
                }
            }

            var totalParams = max;
            string[] arrayParam = new string[totalParams + 1];
            for (int i = 0; i < arrayParam.Length; i++)
            {
                if (sources != null && sources.Length > i)
                {
                    arrayParam[i] = sources[i];
                }
                else if (defaultValue != null && defaultValue.Length > i)
                {
                    arrayParam[i] = defaultValue[i];
                }
                else
                {
                    arrayParam[i] = string.Empty;
                }
            }

            return arrayParam;
        }

        public string DoRewrite(string[] sources)
        {
            return CustomStringFormat(templateFormat, GetParams(sources));
            // return string.Format(templateFormat,GetParams(sources));
        }

        /*[Button]
        private void Test()
        {
            Debug.Log(CustomStringFormat(templateFormat,defaultValue));
        }*/

        public string CustomStringFormat(string template, string[] args)
        {
            // Replace the placeholder with parameter values
            for (int i = 0; i < args.Length; i++)
            {
                template = Regex.Replace(template, $"\\{{{i}\\}}", args[i]);
            }

            // If there are any unmatched placeholders left, remove them alongside preceding semicolons
            template = Regex.Replace(template, ";?\\{\\d+\\}", string.Empty);

            return template;
        }
    }
}