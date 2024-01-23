using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class TalentTreeData
	{
		public List<TalentConfig> talentConfigs;
	}


	[System.Serializable]
	public class TalentConfig
	{
		public string talentId;
	}
}