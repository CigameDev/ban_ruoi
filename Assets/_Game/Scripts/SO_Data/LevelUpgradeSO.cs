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
        public List<IReward> rewardis;
        public List<Reward> rewards;
		public string unlock;
	}


    [System.Serializable]
    public class Reward
	{
		public RewardType type;
		public int value;
	}
	public enum RewardType
	{
		Energy,
		EquipmentCommon,
		EquipmentRare,
		EquipmentEpic,
		Gold,
		Gem,
		SkillPoint,
		EvolutionPoint,
		GoldKey,
		SilverKey
	}




	
}