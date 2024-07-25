using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
       fileName = "ChapterRewardReadDatabase.asset",
       menuName = "Database Load Data Handler/ChapterRewardReadDatabase",
       order = 120)]
    public class ChapterRewardReadDatabase : SerializedScriptableObject,IDatabaseLoad
    {
        public Dictionary<string, BaseItem> baseItemConfig;

        public ChapterRewardConfigVariable dataVariable;

#if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            dataVariable.Value.chapterRewardSlots.Clear();

            var newData = new List<ChapterRewardSlot>();
            var entities = Bgdb_ChapterReward.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach (var item in entities)
            {
                ChapterRewardSlot slot = new ChapterRewardSlot();
                slot.chapter = item.Bgdb_Map;
                slot.wave = item.Bgdb_Wave;
                string s = item.Bgdb_Rewards;
                string[] rewardPairs = s.Split('|');
                slot.rewards = new();
                foreach (var pair in rewardPairs)
                {
                    string[] rewardData = pair.Split(';');
                    string name = rewardData[0];
                    int quantity = int.Parse(rewardData[1]);

                    BaseItem baseItem = baseItemConfig.FirstOrDefault(x => x.Key == name).Value;
                    if (baseItem != null)
                    {
                        ItemInventoryReward itemInventoryReward = new ItemInventoryReward();
                        itemInventoryReward.item = baseItem;
                        itemInventoryReward.amount = quantity;
                        slot.rewards.Add(itemInventoryReward);
                    }
                }
                newData.Add(slot);
            }
            dataVariable.Value.chapterRewardSlots = newData;
            EditorUtility.SetDirty(dataVariable);
            AssetDatabase.SaveAssetIfDirty(dataVariable);
        }
#endif

        public List<string> GetFeatures()
        {
            return new List<string>()
            {
                "Chapter Reward"
            };
        }

        public List<string> GetDesFeatures()
        {
            return new List<string>()
            {
                "Chapter Reward"
            };
        }

        public void LoadDatabase(string feature)
        {
            #region UNITY_EDITOR

            switch (feature)
            {
                case "Chapter Reward":
                    LoadData();
                    break;
                default: break;
            }

            #endregion
        }
    }

    [System.Serializable]
    public class ChapterRewardConfig
    {
        public List<ChapterRewardSlot> chapterRewardSlots;
    }


    [System.Serializable]
    public class ChapterRewardSave
    {
        public int lastClaimedIndex = -1;//phan tu cuoi cung da claim (List ChapterRewardSlot)
        public int lastClaimableIndex = -1;//phan tu cuoi cung ma nguoi choi co the claim(List ChapterRewardSlot)
    }

    [System.Serializable]
    public class ChapterRewardSlot
    {
        public int chapter;
        public int wave;
        [SerializeReference]
        public List<IReward> rewards;
        public bool isClaimed;
    }

}