using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
        fileName = "EquipmentReadDatabase.asset",
        menuName = "Database Load Data Handler/EquipmentReadDatabase",
        order = 120)]
    public class EquipmentReadDatabase : SerializedScriptableObject, IDatabaseLoad
    {
        public EquipmentBaseStatsConfigVariable equipmentBaseStatsConfigVariable;
        public EquipmentUpgradeConfigVariable equipmentUpgradeConfigVariable;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostVariable;
        public EquipmentStatsDataConfigVariable equipmentStatsDataConfigVariable;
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
            Debug.Log("<color=green>Load Equipment Stat Base Done</color>");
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
                    baseStatIncrease = x.Bgdb_baseStat / 100f,
                    levelIncrease = x.Bgdb_StatPerLevel,
                    numberOption = x.Bgdb_NumberStatsOption,
                    maxLevel = x.Bgdb_MaxLevel,
                    rarity = rarityTierConfig[x.Bgdb_Rarity]
                });
                lst.Add(new EquipmentUpgradeByRarity()
                {
                    itemTier = sTier,
                    baseStatIncrease = x.Bgdb_baseStatIncrease_S / 100f,
                    levelIncrease = x.Bgdb_StatPerLevel_S,
                    numberOption = x.Bgdb_NumberStatsOption,
                    maxLevel = x.Bgdb_MaxLevel,
                    rarity = rarityTierConfig[x.Bgdb_Rarity]
                });
            });
            equipmentUpgradeConfigVariable.Value = config;
            EditorUtility.SetDirty(equipmentUpgradeConfigVariable);
            AssetDatabase.SaveAssetIfDirty(equipmentUpgradeConfigVariable);
            Debug.Log("<color=green>Load Equipment Stat Increase Done</color>");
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
            upgradeCostVariable.Value.lstCost = lstCost.OrderBy(x => x.level).ToList();
            EditorUtility.SetDirty(upgradeCostVariable);
            AssetDatabase.SaveAssetIfDirty(upgradeCostVariable);
        }


        [BoxGroup("Equipment List")] public string folderIconEquipment;
        [BoxGroup("Equipment List")] public bool autoCreate = false;

        [BoxGroup("Equipment List")] [ShowIf("autoCreate")]
        public string folderSOEquipment;

        [BoxGroup("Equipment List")]
        [Button]
        private void LoadDatabaseEquipment()
        {
            var equipmentTemplate = GameDatabase.Instance.GetItems<CharacterEquipmentItem>().First();
            var databaseSetTemplate = GameDatabase.Instance.GetItems<CharacterEquipmentSet>().First();
            Debug.Log("<color=yellow>Start Load Equipment Database</color>");
            Dictionary<string, Bgdb_EquipmentList> dictEquip = new Dictionary<string, Bgdb_EquipmentList>();
            var data = Bgdb_EquipmentList.FindEntities(x => true);
            foreach (var d in data)
            {
                dictEquip.Add(d.Bgdb_equipId, d);
            }

            GameDatabase.Instance.ReloadData();
            var equipLst = GameDatabase.Instance.GetItems<CharacterEquipmentItem>();
            var allTier = GameDatabase.Instance.GetItems<ItemTier>().OrderBy(x => x.level).ToList();
            foreach (var u in dictEquip)
            {
                var equip = u.Value;
                var findEquip = equipLst.FirstOrDefault(x => x.ID == equip.Bgdb_inGameID);
                if (findEquip == null)
                {
                    if (!autoCreate) continue;
                    findEquip = ScriptableObject.CreateInstance<CharacterEquipmentItem>();
                    findEquip.ID = equip.Bgdb_inGameID;
                    var path = $"{folderSOEquipment}/{equip.Bgdb_inGameID}.asset";
                    findEquip.category = equipmentTemplate.category;
                    findEquip.weightInventory = equipmentTemplate.weightInventory;

                    if (!File.Exists(path))
                    {
                        AssetDatabase.CreateAsset(findEquip, path);
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                        GameDatabase.Instance.items.Add(findEquip);
                    }
                }

                findEquip.databaseID = equip.Bgdb_equipId;
                var findSet = GameDatabase.Instance.GetItems<CharacterEquipmentSet>()
                    .FirstOrDefault(x => x.ID == equip.Bgdb_setId);

                if (findSet == null)
                {
                    if (autoCreate)
                    {
                        findSet = ScriptableObject.CreateInstance<CharacterEquipmentSet>();
                        var path = $"{folderSOEquipment}/{equip.Bgdb_setId}.asset";
                        findSet.ID = equip.Bgdb_setId;
                        findSet.category = databaseSetTemplate.category;

                        if (!File.Exists(path))
                        {
                            AssetDatabase.CreateAsset(findSet, path);
                            AssetDatabase.SaveAssets();
                            AssetDatabase.Refresh();
                            GameDatabase.Instance.items.Add(findSet);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Define equip {equip.Bgdb_setId} but not found");
                    }
                }

                if (findSet != null)
                {
                    findSet.itemTier =
                        (!string.IsNullOrWhiteSpace(equip.Bgdb_setTier) ? allTier.Last() : allTier[0]);
                    EditorUtility.SetDirty(findSet);
                }

                findEquip.equipmentSet = findSet;

                findEquip.Names[0].Value = equip.Bgdb_equipName;
                findEquip.Descriptions[0].Value = equip.Bgdb_equipDes;
                if (!string.IsNullOrWhiteSpace(equip.Bgdb_equipImgPath))
                {
                    var pathIcon = $"{folderIconEquipment}/{equip.Bgdb_equipImgPath}";
                    try
                    {
                        var assetImg = AssetDatabase.LoadAssetAtPath<Sprite>(pathIcon);
                        if (assetImg != null)
                        {
                            findEquip.Icons[0].Value = assetImg;
                        }
                        else
                        {
                            Debug.LogWarning($"Not Found Icon for equipment at path {pathIcon}");
                        }
                    }
                    catch (Exception)
                    {
                        Debug.LogWarning($"Process Icon failed for equipment at path {pathIcon}");
                    }
                }

                if (slotKeyConfig.TryGetValue(equip.Bgdb_equipSlotType, out var slotType))
                {
                    findEquip.characterEquipmentSlot = slotType;
                }
                else
                {
                    Debug.LogError($"Define slot {equip.Bgdb_equipSlotType} Not Found");
                }

                EditorUtility.SetDirty(findEquip);
                AssetDatabase.SaveAssetIfDirty(findEquip);
            }

            Debug.Log("<color=green>Load Equipment Database Done</color>");
        }

        [BoxGroup("Equipment Options")] public List<ItemRarityTier> rarityTiers;
        [BoxGroup("Equipment Options")] public Dictionary<string, StatType> dictStatType;
        [BoxGroup("Equipment Options")] public Dictionary<string, StatModType> dictStatModType;
        [BoxGroup("Equipment Options")] public Dictionary<string, ModifiedType> dictModType;

        [BoxGroup("Equipment Options")]
        [Button]
        private void LoadDatabaseEquipmentOptions()
        {
            // var e = equipmentStatsDataConfigVariable.Value.equipmentStatsData;
            var newData = new List<EquipmentStatsData>();
            var allOptions = Bgdb_EquipmentOptions.FindEntities(x => true);
            var allEquip = GameDatabase.Instance.GetItems<CharacterEquipmentItem>();
            foreach (var options in allOptions)
            {
                var equip = allEquip.FirstOrDefault(x => x.databaseID == options.Bgdb_equipmentID);
                if (equip == null)
                {
                    Debug.LogError("Equip not found");
                    continue;
                }


                AddOptionIndex(rarityTiers[0], options.Bgdb_rareBonus, equip, newData);
                AddOptionIndex(rarityTiers[1], options.Bgdb_epicBonus, equip, newData);
                AddOptionIndex(rarityTiers[2], options.Bgdb_legendBonus, equip, newData);
                AddOptionIndex(rarityTiers[3], options.Bgdb_ancientBonus, equip, newData);
            }

            equipmentStatsDataConfigVariable.Value.equipmentStatsData = newData;
            EditorUtility.SetDirty(equipmentStatsDataConfigVariable);
            AssetDatabase.SaveAssetIfDirty(equipmentStatsDataConfigVariable);
        }

        private void AddOptionIndex(ItemRarityTier rarityTier, string optionsBgdbRareBonus,
            CharacterEquipmentItem equip, List<EquipmentStatsData> newData)
        {
            
            var mod = ReadDataStatsMod(optionsBgdbRareBonus);
            if (mod == null) return;
            newData.Add(new EquipmentStatsData()
            {
                characterEquipmentItem = equip,
                rarityTier = rarityTier,
                valueModified = ReadDataStatsMod(optionsBgdbRareBonus),
                effectItems = null
            });
        }

        private StatModifier ReadDataStats(string stringConfig)
        {
            if (string.IsNullOrWhiteSpace(stringConfig)) return null;
            var configs = stringConfig.Split(";");
            var clone = new StatModifier(
                Convert.ToInt32(configs[1]),
                dictStatModType[configs[0].ToLower()],
                dictStatType[configs[0].ToLower()],
                null
            );
            return clone;
        }
        
        private ValueModified ReadDataStatsMod(string stringConfig)
        {
            if (string.IsNullOrWhiteSpace(stringConfig)) return null;
            var configs = stringConfig.Split(";");
            var modType = dictModType[configs[0].ToLower()];
            var clone = new ValueModified()
            {
                modifiedType = dictModType[configs[0].ToLower()],
            };
            switch (modType)
            {
                case ModifiedType.PercentMulti:
                    clone.value = Convert.ToSingle(configs[1])/100f;
                    break;
                default:
                    clone.value = Convert.ToSingle(configs[1]);
                    break;
            }
            return clone;
        }
        
#endif

        public List<string> GetFeatures()
        {
            return new List<string>()
            {
                "EquipmentBaseStats",
                "LoadDatabaseBaseStatIncreaseLevel",
                "LoadDatabaseUpgradeCost",
                "LoadDatabaseEquipment",
                "LoadDatabaseEquipmentOptions"
            };
        }

        public List<string> GetDesFeatures()
        {
            return new List<string>()
            {
                "Import Equipment Base Stats",
                "Import Equipment Base Stat Increase Level",
                "LoadDatabaseUpgradeCost",
                "LoadDatabaseEquipment",
                "LoadDatabaseEquipmentOptions"
            };
        }

        public void LoadDatabase(string feature)
        {
#if UNITY_EDITOR
            switch (feature)
            {
                case "EquipmentBaseStats":
                    LoadDataBaseStats();
                    break;
                case "LoadDatabaseBaseStatIncreaseLevel":
                    LoadDatabaseBaseStatIncreaseLevel();
                    break;
                case "LoadDatabaseUpgradeCost":
                    LoadDatabaseUpgradeCost();
                    break;
                case "LoadDatabaseEquipment":
                    LoadDatabaseEquipment();
                    break;
                case "LoadDatabaseEquipmentOption":
                    LoadDatabaseEquipmentOptions();
                    break;
                default:
                    break;
            }
#endif
        }
    }
}