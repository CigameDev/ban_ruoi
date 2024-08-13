using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
    public class DisplayBoosterBox : BaseBox<ItemDisplayBoosterUI, BoosterInfo>
    {
        public void ShowData(List<EquipmentStatsData> listStatData, StatType statType, SlotInventory mainSlot)
        {
            var boosters = new List<BoosterInfo>();
            for (var i = 0; i < listStatData.Count; ++i)
            {
                var statData = listStatData[i];
                boosters.Add(new BoosterInfo()
                {
                    slotItemRarity = (mainSlot.dataExtend as ItemInstance)?.ItemRarity,
                    statData = statData,
                    level = mainSlot.dataExtend.Level,
                    rank = mainSlot.GetRank(),
                    statType = statType,
                });
            }

            DataSource = boosters;
        }
    }
}