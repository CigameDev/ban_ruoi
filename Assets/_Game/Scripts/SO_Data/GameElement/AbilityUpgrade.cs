using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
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
		public string id;
		public Sprite imageSprite;
		[SerializeReference] [ListDrawerSettings(ShowIndexLabels = true)]
		public List<IAbilityUpgradeController> upgradeControllers;

		public string abilityName;
		
		public string nameCodeI2;
		public string description;
		public List<AbilitiParams> abilitiParams= new ();

		[Button]
		private void UpdatePriorityAll(int priority)
		{
			foreach (var u in upgradeControllers)
			{
				u.SetPriority(priority);
			}
		}

		public string GetName()
		{
			return abilityName;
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


		[Button]
		private void UpdateNameBySO()
		{
			abilityName = this.name;
			nameCodeI2 = this.name;
		}
	}

	public interface IDatabaseUpdate
	{
		object BuildUpgradeController(string[] configs);
		bool IsCanReload();
		void DoUpdate(string[] infoConfigs);

		void SetCanReload(bool canReload);
	}
	
}