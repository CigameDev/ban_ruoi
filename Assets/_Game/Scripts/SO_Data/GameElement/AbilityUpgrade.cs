using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.SO_Data
{
	[CreateAssetMenu(
		fileName = "AbilityUpgrade.asset",
		menuName = "AbilityUpgrade/AbilityUpgrade",
		order = 120)]
	public class AbilityUpgrade : ScriptableObject,ICardData
	{
		public string upgradeName;
		public string upgradeDescription;
		[SerializeReference]
		public AbilityUpgradeController upgradeController;

		public string nameCodeI2;
		public string description;
		public IEnumerable<AbilitiParams> abilitiParams;
		public Sprite imageSprite;
		
		
		public string GetName()
		{
			return name;
		}

		public string GetNameCodeI2()
		{
			return nameCodeI2;
		}

		public string GetDescription()
		{
			return description;
		}

		public IEnumerable<AbilitiParams> GetAbilityParam()
		{
			return abilitiParams;
		}

		public Sprite GetImageSprite()
		{
			return imageSprite;
		}

		public object GetSourceData()
		{
			return this;
		}

		public int GetId()
		{
			return upgradeController.GetId();
		}
	}
	
	
	
}