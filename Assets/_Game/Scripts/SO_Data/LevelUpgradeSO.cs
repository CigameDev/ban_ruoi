using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{

	[CreateAssetMenu(fileName = "LevelUpgradeSO", menuName = "ScriptableObjects/LevelUpgradeSO")]
	public class LevelUpgradeSO : ScriptableObject
	{
		public List<LevelUpgradeConfig> listLevelUpgrade;
	}

	[System.Serializable]
	public class LevelUpgradeConfig
	{
		public int level;
		public int expNeed;
		[SerializeReference]
		public List<IReward> rewards;
		public string unlock;
	}
}