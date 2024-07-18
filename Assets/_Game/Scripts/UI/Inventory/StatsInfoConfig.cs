using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	[System.Serializable]
	public class StatsInfoConfig
	{
		public List<StatExtraInfo> statExtraInfos;
	}

	[System.Serializable]
	public class StatExtraInfo
	{
		public Sprite icon;
		public StatType statType;
		public string statName;
		public string statDescription;
		public string shortName; 
	}
	
}