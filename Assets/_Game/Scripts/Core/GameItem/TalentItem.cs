using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[CreateAssetMenu(menuName = "Game Item SO/Talent Item",fileName = "TalentItem.asset")]
	public class TalentItem : InventoryAbstractItem
	{
		public bool isSpecial = false;
		public List<EffectActiveConfig> effectActiveConfigs;
		public List<UpgradeCostConfig> upgradeCostConfigs;
	}
	
	
	
	[System.Serializable]
	public class EffectActiveConfig
	{
		[SerializeReference]
		public IEffectController effect;
		public DoubleValueLevel levelStats;
	}

	[System.Serializable]
	public class UpgradeCostConfig
	{
		public BaseAbstractItem itemCost;
		public DoubleValueLevel amountByLevel;
	}
}