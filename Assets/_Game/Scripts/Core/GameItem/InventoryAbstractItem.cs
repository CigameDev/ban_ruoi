using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	public abstract class InventoryAbstractItem : BaseAbstractItem
	{
		public int rank;
		public int weightInventory;
		public virtual IExtendData Data => new ItemInstance()
		{
			Level = 1,
		};
	}
	
}