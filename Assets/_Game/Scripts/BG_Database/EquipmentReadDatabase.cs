using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
        fileName = "EquipmentReadDatabase.asset",
        menuName = "Database Load Data Handler/EquipmentReadDatabase",
        order = 120)]
    public class EquipmentReadDatabase : SerializedScriptableObject
    {
        public EquipmentBaseStatsConfigVariable equipmentBaseStatsConfigVariable;
        public EquipmentUpgradeConfigVariable equipmentUpgradeConfigVariable;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostVariable;
        public Dictionary<string, CharacterEquipmentSlot> slotKeyConfig;
        public Dictionary<string, StatType> statTypeKeyConfig;
        public Dictionary<string, ItemTier> itemTierKeyConfig;
        public Dictionary<string, ItemRarity> rarityTierConfig;


        #if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            LoadDataBaseStats();
            LoadDatabaseBaseStatIncreaseLevel();
        }

        [Button]
        private void LoadDataBaseStats()
        {
            Debug.Log("<color=yellow>Start Load Equipment Stat Base</color>");
            var config = new EquipmentBaseStatsConfig();
            config.equipmentBaseStatsList = new();
            var lst = config.equipmentBaseStatsList;
            Bgdb_EquipmentBaseStats.ForEachEntity(x =>
            {
                lst.Add(new EquipmentBaseStats()
                {
                    characterEquipmentSlot = slotKeyConfig[x.Bgdb_EquipmentType.ToLower()],
                    statModifier = new StatModifier(x.Bgdb_StatValue, StatModType.Flat,
                        statTypeKeyConfig[x.Bgdb_StatType.ToLower()], null),
                    itemTier = itemTierKeyConfig[(x.Bgdb_ItemTier ?? string.Empty).ToLower()]
                });
            });
            equipmentBaseStatsConfigVariable.Value = config;
            EditorUtility.SetDirty(equipmentBaseStatsConfigVariable);
            AssetDatabase.SaveAssetIfDirty(equipmentBaseStatsConfigVariable);
            Debug.Log("<color=green>Start Load Equipment Stat Base Done</color>");
        }

        [Button]
        private void LoadDatabaseBaseStatIncreaseLevel()
        {
            Debug.Log("<color=yellow>Start Load Equipment Stat Increase</color>");
            var config = new EquipmentUpgradeConfig();
            config.equipmentUpgradeByRarities = new();
            var lst = config.equipmentUpgradeByRarities;
            var normalTier = itemTierKeyConfig.Values.ToList()[0];
            var sTier = itemTierKeyConfig.Values.ToList()[1];
            Bgdb_EquipmentUpgradeInfo.ForEachEntity(x =>
            {
                lst.Add(new EquipmentUpgradeByRarity()
                {
                    itemTier = normalTier,
                    baseStatIncrease = x.Bgdb_baseStat/100f,
                    levelIncrease = x.Bgdb_StatPerLevel,
                    numberOption = x.Bgdb_NumberStatsOption,
                    maxLevel = x.Bgdb_MaxLevel,
                    rarity = rarityTierConfig[x.Bgdb_Rarity]
                });
                lst.Add(new EquipmentUpgradeByRarity()
                {
                    itemTier = sTier,
                    baseStatIncrease = x.Bgdb_baseStatIncrease_S/100f,
                    levelIncrease = x.Bgdb_StatPerLevel_S,
                    numberOption = x.Bgdb_NumberStatsOption,
                    maxLevel = x.Bgdb_MaxLevel,
                    rarity = rarityTierConfig[x.Bgdb_Rarity]
                });
            });
            equipmentUpgradeConfigVariable.Value = config;
            EditorUtility.SetDirty(equipmentUpgradeConfigVariable);
            AssetDatabase.SaveAssetIfDirty(equipmentUpgradeConfigVariable);
            Debug.Log("<color=green>Start Load Equipment Stat Increase Done</color>");
        }

        [Button]
        private void LoadDatabaseEquipment()
        {
            Dictionary<string, Bgdb_EquipmentList> dictEquip = new Dictionary<string, Bgdb_EquipmentList>();
            var data = Bgdb_EquipmentList.FindEntities(x => true);
            foreach (var d in data)
            {
                dictEquip.Add(d.Bgdb_equipId, d);
            }
            
            
        }
        
        [Button]
        private void LoadDatabaseUpgradeCost()
        {
            var lstCost = new List<CharacterEquipmentUpgradeCost>();
                
            Bgdb_EquipmentUpgradeCost.ForEachEntity(x =>
            {
                lstCost.Add(new CharacterEquipmentUpgradeCost()
                {
                    level = x.Bgdb_level,
                    goldRequired = (int)x.Bgdb_goldCost,
                    chipsetRequired = (int)x.Bgdb_chipsetCost
                });
            });
            upgradeCostVariable.Value.lstCost = lstCost.OrderBy(x=>x.level).ToList();
            EditorUtility.SetDirty(upgradeCostVariable);
            AssetDatabase.SaveAssetIfDirty(upgradeCostVariable);

        }
        #endif
    }
}