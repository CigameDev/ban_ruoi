using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static BansheeGz.BGDatabase.BGEntitySheetDataInfo;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
      fileName = "LevelRewardReadDatabase.asset",
      menuName = "Database Load Data Handler/LevelRewardReadDatabase",
      order = 120)]
    public class LevelRewardReadDatabase : SerializedScriptableObject
    {
        public Dictionary<string, BaseItem> baseItemConfig;
        public Dictionary<string, ItemRarity> itemRarityConfig;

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

                slot.itemInventoryRewards = new();
                slot.equipmentReward = new PackageReward();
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
                        slot.itemInventoryRewards.Add(itemInventoryReward);
                    }
                }    


                levelData.Add(slot);
            }

            levelRewardData.Value.levelRewardSlots = levelData;
            EditorUtility.SetDirty(levelRewardData);
            AssetDatabase.SaveAssetIfDirty(levelRewardData);
        }
#endif

    }
    [System.Serializable]
    public class LevelRewardSlot
    {
        public int level;
        public int exp;
        public int expTotal;
        [SerializeReference]
        public List<IReward> itemInventoryRewards;
        [SerializeReference]
        public IReward equipmentReward;
        public string unlock;
    }

    [System.Serializable]
    public class LevelRewardConfig
    {
        public List<LevelRewardSlot> levelRewardSlots;
    }
}