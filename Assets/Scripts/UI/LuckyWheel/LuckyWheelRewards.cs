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
}
