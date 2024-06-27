using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Equipment
{
	[System.Serializable]
	public class EquipmentBaseStatsConfig
	{
		public List<EquipmentBaseStats> equipmentBaseStatsList;
	}


	[System.Serializable]
	public class EquipmentBaseStats
	{
		public CharacterEquipmentSlot characterEquipmentSlot;
		public ItemTier itemTier;
		public StatModifier statModifier;
	}
}