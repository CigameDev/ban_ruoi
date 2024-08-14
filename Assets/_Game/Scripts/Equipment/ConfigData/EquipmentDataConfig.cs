using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShip.Core;
using SpaceShip.UI;
using UnityEngine;

namespace SpaceShip.Equipment
{
    public class EquipmentDataConfig
    {
    }

    [System.Serializable]
    public class EquipmentStatsDataConfig
    {
        public List<EquipmentStatsData> equipmentStatsData;

        public List<EquipmentStatsData> FindStatsData(CharacterEquipmentItem getItem, ItemRarity itemInstanceItemRarity)
        {
            return equipmentStatsData?.Where(x =>
                x.characterEquipmentItem == getItem && x.rarityTier.tierLevel <= itemInstanceItemRarity.level).ToList();
        }

        public List<EquipmentStatsData> FindAllStatsData(CharacterEquipmentItem getItem)
        {
            return equipmentStatsData?.Where(x => x.characterEquipmentItem == getItem).ToList();
        }

        public EquipmentStatsData FindStatData(CharacterEquipmentItem getItem, int rarityTierLevel)
        {
            return equipmentStatsData?.FirstOrDefault(entry =>
                entry.characterEquipmentItem == getItem && entry.rarityTier.tierLevel == rarityTierLevel);
        }
    }

    [System.Serializable]
    public class EquipmentStatsData
    {
        public CharacterEquipmentItem characterEquipmentItem;
        public ItemRarityTier rarityTier;
        public StatModifier statModifier;
        public ValueModified valueModified;
        public EffectItem effectItems;
    }

    [System.Serializable]
    public class CharacterEquipmentRarityIncreaseConfig
    {
        public List<CharacterEquipmentRarityIncrease> equipmentRarityIncreases;
    }

    [System.Serializable]
    public class CharacterEquipmentRarityIncrease
    {
        public ItemRarityTier itemRarityTier;
        public ItemRarity itemRarity;
        public float percentPerLevel;
        public int maxLevel;
    }

    [System.Serializable]
    public class CharacterEquipmentUpgradeCostConfig
    {
        public List<CharacterEquipmentUpgradeCost> lstCost;
    }

    [System.Serializable]
    public class CharacterEquipmentUpgradeCost
    {
        public int level;
        public int goldRequired;

        public int chipsetRequired;
        // public CharacterEquipmentSlot equipmentSlotType;
        // public List<ItemAndQuantity> priceCost;
    }

    [System.Serializable]
    public class ItemAndQuantity
    {
        public BaseItem item;
        public int amount;
    }
}