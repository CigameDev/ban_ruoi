using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LWRewardNumberRateSO", menuName = "Game02/LWRewardNumberRateSO", order = 103)]
public class LWRewardNumberRateSO : ScriptableObject
{
    public float lowRewardRate;
    public float midRewardRate;
    public float highRewardRate;

    [Button]
    private void LoadFromDGDB()
    {
        var entities = Bgdb_LuckyWheelRewardNumb.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        if (entities[0] == null) return;
        lowRewardRate = entities[0].Bgdb_one_reward;
        midRewardRate = entities[0].Bgdb_three_rewards;
        highRewardRate = entities[0].Bgdb_five_rewards;
    }
}
