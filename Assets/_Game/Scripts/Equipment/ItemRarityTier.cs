using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	
	[CreateAssetMenu(menuName = "Game Item SO/ItemRarityTier",fileName = "ItemRarityTier.asset")]
	public class ItemRarityTier : BaseAbstractItem
	{
		public int level;
	}
	
}