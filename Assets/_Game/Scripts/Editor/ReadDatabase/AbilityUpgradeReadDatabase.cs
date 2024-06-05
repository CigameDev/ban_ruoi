using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
	    public Dictionary<string, IRewriteConfig> dictRewrite;
	    public Dictionary<string, IDatabaseUpdate> configParses;
	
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
	
	            var level2Upgrade = abiConfig.abilityShooterController.FindUpgrade("1").upgradeControllers;
	            ClearBeforeLoad(level2Upgrade);
	            AddUpgrades(updateAbiInfo.Bgdb_level2, level2Upgrade);
	
	            var level4Upgrade = abiConfig.abilityShooterController.FindUpgrade("2").upgradeControllers;
	            ClearBeforeLoad(level4Upgrade);
	            AddUpgrades(updateAbiInfo.Bgdb_level4, level4Upgrade);
	
	            var evo1 = abiConfig.abilityShooterController.FindUpgrade("3").upgradeControllers;
	            ClearBeforeLoad(evo1);
	            AddUpgrades(updateAbiInfo.Bgdb_evo1, evo1);
	
	            var evo2 = abiConfig.abilityShooterController.FindUpgrade("4").upgradeControllers;
	            ClearBeforeLoad(evo2);
	            AddUpgrades(updateAbiInfo.Bgdb_evo2, evo2);
	
	            var evo3 = abiConfig.abilityShooterController.FindUpgrade("5").upgradeControllers;
	            ClearBeforeLoad(evo3);
	            AddUpgrades(updateAbiInfo.Bgdb_evo3, evo3);
	
	            var final = abiConfig.abilityShooterController.FindUpgrade("6").upgradeControllers;
	            ClearBeforeLoad(final);
	            AddUpgrades(updateAbiInfo.Bgdb_final, final);
	        }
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
	        return $"dmg;{bgdbBaseDamage};900;perMulti";
	    }
	
	    private string BuildStringConfigBaseCooldown(string bgdbBaseDamage)
	    {
	        if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
	        return $"cd;{bgdbBaseDamage};900;f";
	    }
	
	    private string BuildStringConfigBaseBulletNumber(string bgdbBaseDamage)
	    {
	        if (string.IsNullOrWhiteSpace(bgdbBaseDamage)) return string.Empty;
	        return $"num;{bgdbBaseDamage};900;f";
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
	
	            (targetUpdate as IDatabaseUpdate).DoUpdate(infoConfigs);
	        }
	        else
	        {
	            Debug.LogError($"Not Found template for upgrade with key {keyUpgrade}");
	        }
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
	
	    public string DoRewrite(string[] sources)
	    {
	        return string.Format(templateFormat, sources.Cast<object>().ToArray());
	    }
	}
}