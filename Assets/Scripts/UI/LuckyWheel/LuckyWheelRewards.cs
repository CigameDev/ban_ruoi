using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "LuckyWheelRewards", menuName = "Game02/LuckyWheelRewards", order = 102)]
public class LuckyWheelRewards : BaseListGameData<RewardItem>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "name")]
    public List<RewardItem> listRewardItems;


#if UNITY_EDITOR
    protected override List<RewardItem> Data => listRewardItems;

#endif

    [Button]
    private void LoadFromDGDB()
    {
        var entities = Bgdb_LuckyWheelReward.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        foreach (Bgdb_LuckyWheelReward entity in entities)
        {
            var reward = listRewardItems.Find(r => r.id == entity.Bgdb_reward_id);
            if(reward != null)
            {
                reward.rewardChance = entity.Bgdb_reward_chance;
                reward.amountMin = entity.Bgdb_amount_min;
                reward.amountMax = entity.Bgdb_amount_max;
            }
        }
    }
}
