using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Equipment
{
	[CreateAssetMenu(menuName = "Game Item SO/CharacterEquipmentItem",fileName = "CharacterEquipmentItem.asset")]
	public class CharacterEquipmentItem : BaseEquipmentItem
	{
		public CharacterEquipmentSlot characterEquipmentSlot;
		public CharacterEquipmentSet equipmentSet;
	}
	
}