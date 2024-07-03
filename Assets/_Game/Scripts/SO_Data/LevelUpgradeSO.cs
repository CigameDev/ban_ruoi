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

		public int GetRequireExpNextLevel(int level)
		{
			int result =0;
			for(int i = 0; i < level; i++)
			{
				if(level <  listLevelUpgrade.Count)
				{
					result += listLevelUpgrade[i].expNeed;
				}	
				else
				{
					result += 5000;
				}	
			}	
			return result;
		}	

		public int GetRequireExpPreLevel(int level)
		{
            int result = 0;
            for (int i = 0; i < level -1; i++)
            {
                if (level < listLevelUpgrade.Count)
                {
                    result += listLevelUpgrade[i].expNeed;
                }
                else
                {
                    result += 5000;
                }
            }
            return result;
        }	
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