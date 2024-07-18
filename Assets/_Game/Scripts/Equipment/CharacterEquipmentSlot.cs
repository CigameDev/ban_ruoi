using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	[CreateAssetMenu(menuName = "Game Item SO/CharacterEquipmentSlot",fileName = "CharacterEquipmentSlot.asset")]
	public class CharacterEquipmentSlot : BaseAbstractItem
	{
		public BaseItem upgradeMaterial;
		public int priority;
	}
	
}