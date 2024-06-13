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

[CreateAssetMenu(fileName = "DropItemsList", menuName = "Game02/DropItems", order = 1)]
public class DropItems_SO : BaseListGameData<DropItem>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "item")]
    public List<DropItem> listDropItems;


#if UNITY_EDITOR
    protected override List<DropItem> Data => listDropItems;

#endif
    [Button]
    private void LoadFromDGDB()
    {
        
        foreach (DropItem dropitem in listDropItems)
        {
            List<float> rates = new();
            rates = GetListRates(dropitem.key);
            if (rates.Count <= 0) continue;
            for (var i = 0; i < dropitem.dropItemRates.Count; i++)
            {
                dropitem.dropItemRates[i].multiple = rates[i];
            }
        }
    }

    private List<float> GetListRates(string key)
    {
        List<float> rates = new();
        var entities = Bgdb_DropItemRateByEnemy.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        foreach (Bgdb_DropItemRateByEnemy entity in entities)
        {
            switch (key)
            {
                case "mini_hp":
                    rates.Add(entity.Bgdb_mini_hp);
                    break;
                case "minor_hp":
                    rates.Add(entity.Bgdb_minor_hp);
                    break;
                case "gold_drop_rate":
                    rates.Add(entity.Bgdb_gold_drop_rate);
                    break;
                case "rocket_drop_rate":
                    rates.Add(entity.Bgdb_rocket_drop_rate);
                    break;
                case "equipment_drop_rate":
                    rates.Add(entity.Bgdb_equipment_drop_rate);
                    break;
            }
        }
        return rates;
    }
}
