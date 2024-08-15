using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class PlaneDataEvent : UnityEvent<PlaneData>
    {
    }

    [CreateAssetMenu(
        fileName = "PlaneDataVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "PlaneData",
        order = 120)]
    public class PlaneDataVariable : BaseVariable<PlaneData, PlaneDataEvent>
    {
        public PlayerDataVariable playerDataVariable;
        public EquipmentUpgradeConfigVariable dataStatsByRarity;
        public EquipmentBaseStatsConfigVariable dataBaseStats;
        public EquipmentStatsDataConfigVariable equipmentStatsDataConfigVariable;
        public AbilityShooterItem startShooter;
        public List<AbilityShooterItem> _abilityShooterItems = new List<AbilityShooterItem>();

        public List<AbilityShooterItem> AbilityShooterItems
        {
            get
            {
                if (_abilityShooterItems == null)
                {
                    _abilityShooterItems = new List<AbilityShooterItem>();
                }

                return _abilityShooterItems;
            }
        }

        public StatModifier CalculateEquipmentStat(CharacterEquipmentItem item, ItemInstance itemInfo,
            bool applyOption = true)
        {
            //tính chỉ số gốc theo item tier(A,SSS) và loại item
            var baseStatData = dataBaseStats.Value.GetBaseStatMod(item);
            if (baseStatData != null && baseStatData.statModifier != null)
            {
                var modBase = baseStatData.statModifier.Clone();
                var dataStats = dataStatsByRarity.Value.FindStatsData(item
                    , itemInfo.ItemRarity);
                if (dataStats != null)
                {
                    modBase.Value = Mathf.CeilToInt(modBase.Value * dataStats.baseStatIncrease);
                    var level = Mathf.Min(dataStats.maxLevel, itemInfo.levelItem);
                    modBase.Value += Mathf.CeilToInt(((level - 1) * dataStats.levelIncrease) * modBase.Value);
                }

                if (applyOption)
                {
                    //apply option stat
                    var options = GetEquipmentStatsData(item, itemInfo);
                    float addValue = 0;
                    foreach (var x in options)
                    {
                        if (x.valueModified != null)
                        {
                            addValue += x.valueModified.GetValue(modBase.Value);
                        }
                    }

                    modBase.Value += (int)addValue;
                }

                return modBase;
            }

            return null;
        }

        public List<EquipmentStatsData> GetEquipmentStatsData(CharacterEquipmentItem item, ItemInstance itemInfo)
        {
            return equipmentStatsDataConfigVariable.Value.FindStatsData(item, itemInfo.ItemRarity);
        }
        
        public List<EquipmentStatsData> GetEquipmentAllStatsData(CharacterEquipmentItem item)
        {
            return equipmentStatsDataConfigVariable.Value.FindAllStatsData(item);
        }

        public EquipmentStatsData GetEquipmentStatData(CharacterEquipmentItem item, int rarityTierLevel)
        {
            return equipmentStatsDataConfigVariable.Value.FindStatData(item, rarityTierLevel);
        }

        public void ApplyEquipmentEquip(PlaneData planeData)
        {
            planeData.Equipments.Clear();
            //lấy tất cả item equip
            foreach (var equip in playerDataVariable.Value.Inventory.GetItems<CharacterEquipmentItem>())
            {
                var item = equip.GetItem() as CharacterEquipmentItem;
                if (item == null) continue;
                var itemInfo = equip.dataExtend as ItemInstance;
                if (!itemInfo.isEquip) continue;
                planeData.Equipments.Add(equip);

                if (item.attachAbility != null && item.attachAbility.Count > 0)
                {
                    foreach (var a in item.attachAbility)
                    {
                        if (a == null) continue;
                        if (a.isAttackPattern)
                        {
                            planeData.startShooter = a;
                        }
                        else
                        {
                            planeData.AbilityShooterItems.Add(a);
                        }
                    }
                }

                var modStat = CalculateEquipmentStat(item, itemInfo, true);
                if (modStat != null)
                {
                    planeData.statModifiers.Add(modStat);
                }
                /*//tính chỉ số gốc theo item tier(A,SSS) và loại item
                var baseStatData = dataBaseStats.Value.GetBaseStatMod(item);
                if (baseStatData != null && baseStatData.statModifier != null)
                {
                    var modBase = baseStatData.statModifier.Clone();
                    var dataStats = dataStatsByRarity.Value.FindStatsData(equip.GetItem() as CharacterEquipmentItem
                        , itemInfo.ItemRarity);
                    if (dataStats != null)
                    {
                        modBase.Value = Mathf.CeilToInt(modBase.Value * dataStats.baseStatIncrease);
                        var level = Mathf.Min(dataStats.maxLevel, itemInfo.levelItem);
                        modBase.Value += Mathf.CeilToInt(((level - 1) * dataStats.levelIncrease) * modBase.Value);
                    }

                    planeData.statModifiers.Add(modBase);
                }*/

                //tính chỉ số scale theo level(cáp max theo config rarity)
                /*if (equip.dataExtend is ItemInstance itemInstance && itemInstance.isEquip)
                {
                    var dataStats = dataStatsByRarity.Value.FindStatsData(equip.GetItem() as CharacterEquipmentItem
                        , itemInstance.ItemRarity);

                    if (dataStats != null)
                    {
                        foreach (var d in dataStats)
                        {
                            var mod = d.statModifier;
                            if (d.rarityTier.level == 1) //common
                            {
                                mod
                            }
                        }
                    }
                }*/
            }
        }
    }
}