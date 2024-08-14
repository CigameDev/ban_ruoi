using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	
	[CreateAssetMenu(menuName = "Game Item SO/ItemRarity",fileName = "ItemRarity.asset")]
	public class ItemRarity : BaseAbstractItem
	{
		public ItemRarityTier itemRarityTier;
		public int level;
		
		public bool CanGradeDown()
		{
			return level % itemRarityTier.tierLevel > 0;
		}
	}
	
}