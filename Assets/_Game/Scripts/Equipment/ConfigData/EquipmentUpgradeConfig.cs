using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Equipment
{
	[System.Serializable]
	public class EquipmentUpgradeConfig
	{
		public EquipmentBaseStatsConfigVariable baseStatsConfigVariable;
		public List<EquipmentUpgradeByRarity> equipmentUpgradeByRarities;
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