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
    private List<DropItemRateByLevel> listItemRateClone;

#if UNITY_EDITOR
    protected override List<DropItemRateByLevel> Data => listItemRateByLevel;

#endif

    public void AddRate(int curLevel, StatType statType, float ratePercenAdd)
    {
        if(listItemRateClone == null || listItemRateClone.Count <= 0)
        {
            listItemRateClone = new();
        }
        listItemRateClone.Clear();
        listItemRateClone = (List<DropItemRateByLevel>)SerializationUtility.CreateCopy(listItemRateByLevel);
        var curLevelObj = listItemRateClone.Find(i => i.level == curLevel);
        if (curLevelObj == null)
        {
            curLevelObj = listItemRateClone[0];
        }
        var key = "";
        switch (statType)
        {
            case StatType.dropRateHeal:
                key = "mini_hp";
                break;
            case StatType.dropRateGold:
                key = "gold_drop_rate";
                break;
            case StatType.dropRateMissile:
                key = "rocket_drop_rate";
                break;
            case StatType.dropRateEquip:
                key = "equipment_drop_rate";
                break;
        }
        var curListDropItem = curLevelObj.listDropItemConfig;
        var dropItem = curListDropItem.Find(i => key == i.key);
        if (dropItem != null)
        {
            dropItem.rate += dropItem.rate * ratePercenAdd;
        }
    }

    public List<DropItemRateByLevel> GetFinalRate()
    {
        if (listItemRateClone == null || listItemRateClone.Count <= 0)
        {
            return listItemRateByLevel;
        }

        return listItemRateClone;
    }

    public void RestRate()
    {
        if (listItemRateClone == null || listItemRateClone.Count <= 0)
        {
            listItemRateClone = new();
        }
        listItemRateClone.Clear();
        listItemRateClone = (List<DropItemRateByLevel>)SerializationUtility.CreateCopy(listItemRateByLevel);
    }

    [Button]
    private void LoadFromDGDB()
    {
        var entities = Bgdb_DropItemRateByLevel.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        foreach (Bgdb_DropItemRateByLevel entity in entities)
        {
            var levelObj = listItemRateByLevel.Find(r => r.level == entity.Bgdb_level);
            if(levelObj == null)
            {
                levelObj = new DropItemRateByLevel();
                levelObj.level = entity.Bgdb_level;
                levelObj.name = "Level "+ entity.Bgdb_level;
                levelObj.id = entity.Bgdb_level - 1;
                levelObj.listDropItemConfig = (List<DropItemConfig>)SerializationUtility.CreateCopy(listItemRateByLevel[0].listDropItemConfig);
                listItemRateByLevel.Add(levelObj);
            } 
            var listDropItemConfig = levelObj.listDropItemConfig;
            foreach (DropItemConfig item in listDropItemConfig)
            {
                float chance = 0f;
                switch (item.key)
                {
                    case "mini_hp":
                        chance = entity.Bgdb_mini_hp;
                        break;
                    case "minor_hp":
                        chance = entity.Bgdb_minor_hp;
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
                        item.rarityRate = entity.Bgdb_equipment_rarity_rate;
                        break;
                }
                item.rate = chance;
            }
        }
    }
}
