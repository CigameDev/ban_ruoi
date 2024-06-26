using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class PackInfo
	{
		public string packName;
		
	}

	public enum RewardType
	{ 
		Gold,
		Gem,
		Material,
		NormalKey,
		EpicKey,
	}

	public enum CurrencyType
	{
		Free,
		Ads,
		Gold,
		Gem,
		NormalKey,
		EpicKey,
		Money
	}

	public class Currency
	{
		public CurrencyType currencyType;
	}
}