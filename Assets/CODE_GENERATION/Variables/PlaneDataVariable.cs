using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class PlaneDataEvent : UnityEvent<PlaneData> { }

	[CreateAssetMenu(
	    fileName = "PlaneDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "PlaneData",
	    order = 120)]
	public class PlaneDataVariable : BaseVariable<PlaneData, PlaneDataEvent>
	{
		
        public PlayerDataVariable playerDataVariable;
        public EquipmentUpgradeConfigVariable dataStatsByRarity;
        public EquipmentBaseStatsConfigVariable dataBaseStats;
        public AbilityShooterItem startShooter;

        public StatModifier CalculateEquipmentStat(CharacterEquipmentItem item,ItemInstance itemInfo)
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

                return modBase;
            }

            return null;
        }
        public void ApplyEquipmentEquip(PlaneData planeData)
        {
            //lấy tất cả item equip
            foreach (var equip in playerDataVariable.Value.Inventory.GetItems<CharacterEquipmentItem>())
            {
                var item = equip.GetItem() as CharacterEquipmentItem;
                if (item == null) continue;
                var itemInfo = equip.dataExtend as ItemInstance;
                if(!itemInfo.isEquip) continue;

                var modStat = CalculateEquipmentStat(item,itemInfo);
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