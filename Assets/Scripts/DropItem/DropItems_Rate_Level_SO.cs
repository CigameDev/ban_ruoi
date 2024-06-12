using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "DropItemsRateByLevel", menuName = "Game02/DropItemsRateByLevel", order = 1)]
public class DropItems_Rate_Level_SO : BaseListGameData<DropItemRateByLevel>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "name")]
    public List<DropItemRateByLevel> listItemRateByLevel;


#if UNITY_EDITOR
    protected override List<DropItemRateByLevel> Data => listItemRateByLevel;

#endif

    [Button]
    private void LoadFromDGDB()
    {
        var entities = Bgdb_DropItemRateByLevel.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        foreach (Bgdb_DropItemRateByLevel entity in entities)
        {
            var levelObj = listItemRateByLevel.Find(r => r.level == entity.Bgdb_level);
            if(levelObj != null)
            {
                var listDropItemConfig = levelObj.listDropItemConfig;
                foreach(DropItemConfig item in listDropItemConfig)
                {
                    float chance = 0f;
                    switch (item.key)
                    {
                        case "mini_hp":
                            chance = entity.Bgdb_mini_hp;
                            break;
                        case "gold_drop_rate":
                            chance = entity.Bgdb_gold_drop_rate;
                            int[] amounts = entity.Bgdb_gold_amount.Split("|")?.Select(Int32.Parse).ToArray();
                            item.amountMin = amounts[0];
                            item.amountMax = amounts[1];
                            break;
                        case "rocket_drop_rate":
                            chance = entity.Bgdb_rocket_drop_rate;
                            break;
                        case "equipment_drop_rate":
                            chance = entity.Bgdb_equipment_drop_rate;
                            break;
                    }
                    item.rate = chance;
                }
            }
        }
    }
}
