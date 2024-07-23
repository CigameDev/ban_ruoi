using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Equipment
{
	[System.Serializable]
	public class EquipmentUpgradeConfig
	{
		public EquipmentBaseStatsConfigVariable baseStatsConfigVariable;
		public List<EquipmentUpgradeByRarity> equipmentUpgradeByRarities;

		public EquipmentUpgradeByRarity FindStatsData(CharacterEquipmentItem getItem, ItemRarity itemInfoItemRarity)
		{
			return equipmentUpgradeByRarities.Where(x => x.itemTier == getItem
				.equipmentSet.itemTier
			&& x.rarity.level <= itemInfoItemRarity.level
			).OrderBy(x => x.rarity.level).Last();
		}

		public EquipmentUpgradeByRarity FindMaxStatsData(CharacterEquipmentItem baseItem, ItemRarity itemInfoItemRarity)
		{
			return equipmentUpgradeByRarities.Where(x => x.itemTier == baseItem.equipmentSet.itemTier && x.rarity.level <= itemInfoItemRarity.level)
                .OrderByDescending(x => x.rarity.level)
                .FirstOrDefault();
		}

		public int GetMaxLevelSystem()
		{
			return equipmentUpgradeByRarities.Last().maxLevel;
		}
	}
	

	[System.Serializable]
	public class EquipmentUpgradeByRarity
	{
		public ItemRarity rarity;
		public ItemTier itemTier;
		public float baseStatIncrease;
		public float levelIncrease;
		public int maxLevel;
		public int numberOption;
	}
}