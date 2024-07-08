using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{

	[CreateAssetMenu(menuName = "Game Item SO/Equipment Blueprint",fileName = "EquipmentBlueprintItem.asset",order = 0)]
	public class EquipmentBlueprintItem : InventoryItem
	{
		public CharacterEquipmentSlot characterEquipmentSlot;
		public ItemRarity rarity;
	}

}