using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShip.UI;
using UnityEngine;

namespace SpaceShip.Equipment
{
    [System.Serializable]
    public class EquipmentBaseStatsConfig
    {
        public List<EquipmentBaseStats> equipmentBaseStatsList;

        public EquipmentBaseStats GetBaseStatMod(CharacterEquipmentItem item)
        {
            return equipmentBaseStatsList?.FirstOrDefault(
                x => x.characterEquipmentSlot == item.characterEquipmentSlot &&
                     x.itemTier == item.equipmentSet.itemTier
            );
        }
    }


    [System.Serializable]
    public class EquipmentBaseStats
    {
        public CharacterEquipmentSlot characterEquipmentSlot;
        public ItemTier itemTier;
        public StatModifier statModifier;
    }
}