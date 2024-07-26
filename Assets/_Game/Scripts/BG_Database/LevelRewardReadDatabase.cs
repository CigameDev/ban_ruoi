using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
      fileName = "LevelRewardReadDatabase.asset",
      menuName = "Database Load Data Handler/LevelRewardReadDatabase",
      order = 120)]
    public class LevelRewardReadDatabase : SerializedScriptableObject,IDatabaseLoad
    {
        private string EquipmentCode = "Equipment";
        public Dictionary<string, BaseItem> baseItemConfig;
        public Dictionary<int, ItemRarity> itemRarityConfig;
        public Dictionary<int,CharacterEquipmentSlot> characterEquipmentSlotConfig;
        public List<ItemPackage> equipmmentsRandom;

        public LevelRewardConfigVariable levelRewardData;

#if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            levelRewardData.Value.levelRewardSlots.Clear();

            var levelData = new List<LevelRewardSlot>();
            var entities = Bgdb_LevelReward.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach (var item in entities)
            {
                LevelRewardSlot slot = new LevelRewardSlot();
                slot.level = item.Bgdb_Level;
                slot.exp = item.Bgdb_Exp;
                int totalExp = 0;
                foreach(var level in levelData)
                {
                    totalExp += level.exp;
                }
                totalExp += slot.exp;
                slot.expTotal = totalExp;
                slot.unlock = item.Bgdb_Unlock;

                string s = item.Bgdb_Rewards;
                string[] rewardPairs = s.Split('|');

                slot.rewards = new();
                foreach (var pair in rewardPairs)
                {
                    string[] rewardData = pair.Split(';');
                    string name = rewardData[0];
                    //int quantity = int.Parse(rewardData[1]);

                    BaseItem baseItem = baseItemConfig.FirstOrDefault(x => x.Key == name).Value;
                    if (baseItem != null)
                    {

                        int quantity = int.Parse(rewardData[1]);

                        ItemInventoryReward itemInventoryReward = new ItemInventoryReward();
                        itemInventoryReward.item = baseItem;
                        itemInventoryReward.amount = quantity;
                        slot.rewards.Add(itemInventoryReward);
                    }
                    else
                    {
                        var equiReward = RandomEquipmentFromCode(pair);
                        if(equiReward != null)
                        {
                            slot.rewards.Add(equiReward);
                        }
                    }    
                }    
                levelData.Add(slot);
            }

            levelRewardData.Value.levelRewardSlots = levelData;
            EditorUtility.SetDirty(levelRewardData);
            AssetDatabase.SaveAssetIfDirty(levelRewardData);
        }
#endif

        private IReward RandomEquipmentFromCode(string code)
        {
            if (!code.Contains(EquipmentCode)) return null;

            string[]parts = code.Split(';');
            string numberPart = parts[1];
            int number = int.Parse(numberPart);
            int rarityEquipment = number / 1000;
            int typeEquipment = (number / 100) % 10;
            int IDEquipemnt = number % 100;
            string idEquip = numberPart.Substring(numberPart.Length - 2);
            ItemInventoryReward reward = new ItemInventoryReward();
            reward.amount = 1;
            var allData = GameDatabase.Instance.GetItems<CharacterEquipmentItem>();
            if (IDEquipemnt != 0)
            {
                var baseItem = allData.FirstOrDefault(x => x.databaseID == idEquip);
                reward.item = baseItem;
                reward.extendData = new ItemInstance();
                reward.extendData.Level = 1;
                reward.extendData.Rarity = itemRarityConfig[rarityEquipment].ID;

            }    
            else
            {
                PackageReward packageReward = new PackageReward();
                packageReward.amount = 1;
                ItemPackage itemPackage = null;
               
                foreach(var packageItem in equipmmentsRandom)
                {
                    if (packageItem.items[0] is ItemRarityExtract itemRarityExtract)
                    {
                        if (itemRarityExtract.itemRarity == itemRarityConfig[rarityEquipment] && itemRarityExtract.itemSlot == characterEquipmentSlotConfig[typeEquipment])
                        {
                            itemPackage = packageItem;
                        }
                    }    
                }    
                packageReward.item = itemPackage;
                return packageReward;
            }

            return reward;
        }    
        
        
        public List<string> GetFeatures()
        {
            return new List<string>()
            {
                "Level Reward"
            };
        }

        public List<string> GetDesFeatures()
        {
            return new List<string>()
            {
                "Level Reward"
            };
        }

        public void LoadDatabase(string feature)
        {
            #region UNITY_EDITOR

            switch (feature)
            {
                case "Level Reward":
                    LoadData();
                    break;
                default: break;
            }

            #endregion
        }
    }
    [System.Serializable]
    public class LevelRewardSlot
    {
        public int level;
        public int exp;
        public int expTotal;
        [SerializeReference]
        public List<IReward> rewards;
        public string unlock;
    }

    [System.Serializable]
    public class LevelRewardConfig
    {
        public List<LevelRewardSlot> levelRewardSlots;
    }
}