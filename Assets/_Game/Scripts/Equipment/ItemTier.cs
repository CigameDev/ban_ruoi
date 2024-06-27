using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{
	
	[CreateAssetMenu(menuName = "Game Item SO/ItemTier",fileName = "ItemTier.asset")]
	public class ItemTier : BaseAbstractItem
	{
		public int level;
	}
	
}