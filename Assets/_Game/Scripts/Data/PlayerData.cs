using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Data
{
	[Serializable]
	public class PlayerData
	{
		public SaveLevelData saveLevelData;

		internal bool IsHasLastSaved()
		{
			return !(saveLevelData == null || saveLevelData.mapId <= 0);
		}
	}

}