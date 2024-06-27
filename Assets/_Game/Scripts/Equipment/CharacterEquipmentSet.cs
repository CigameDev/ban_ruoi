using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	
	[CreateAssetMenu(menuName = "Game Item SO/CharacterEquipmentSet",fileName = "CharacterEquipmentSet.asset")]
	public class CharacterEquipmentSet : BaseAbstractItem
	{
		public ItemTier itemTier;
	}
	
}