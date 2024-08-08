using SpaceShip.Core;
using System;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Equipment
{

    [CreateAssetMenu(menuName = "Game Item SO/CharacterEquipmentItem",fileName = "CharacterEquipmentItem.asset")]
	public class CharacterEquipmentItem : BaseEquipmentItem
	{
		public CharacterEquipmentSlot characterEquipmentSlot;
		public CharacterEquipmentSet equipmentSet;
		public RankBoosterConfig[] rankBoosterConfig;
		public List<BaseItem> attachItems;
		public List<AbilityShooterItem> attachAbility;
		public int Code
		{
			get
			{
				if (Int32.TryParse(ID,out var result))
				{
					return result;
				}
				return 0;
			}
		}

		/*public StatModiferConfig[] GetBoosters(int rankValue)
		{
			var currentRank = Mathf.Max(rank, rankValue);
			var boosterConfig = rankBoosterConfig.Find(x => x.rank == currentRank) ??
			                    rankBoosterConfig.Find(x => x.rank <= currentRank);
			List<StatModiferConfig> statModifiers = new List<StatModiferConfig>();
			if (boosterConfig != null)
			{
				statModifiers.AddRange( boosterConfig.boosters.Select(x => x.booster.ToStatModiferConfig()).ToArray());
				statModifiers.Add( boosterConfig.mainBooster.booster.ToStatModiferConfig());
			}
     
     
			return statModifiers.ToArray();
		}*/
	}
	
	
	
	[System.Serializable]
	public struct BoosterConfig
	{
		public ItemRarity itemRarity;
		public string textDescription;
		public StatSelectorModifer booster;
	}

	public class StatSelectorModifer
	{
	}

	[System.Serializable]
	public class RankBoosterConfig
	{
		public int rank;
		public BoosterConfig mainBooster;
		public PriceConfig[] priceUpLevelProgress;
		public BoosterConfig[] boosters;
	}

	[System.Serializable]
	public class PriceConfig
	{
		public BaseItem item;
		public DoubleValueLevel value;

		public PriceInfo GetDisplayItemInfoAtLevel(int level)
		{
			return new PriceInfo()
			{
				item = item,
				quantity = (float)value.GetValueLevel(level)
			};
		}
	}
	
	
    [System.Serializable]
    public class PriceInfo
    {
        public BaseItem item;
        public double quantity;
        public double existItem;
    }
}