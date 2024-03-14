using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Data
{
	[Serializable]
	public class PlayerData
	{
		public float goldNumber = 2000;
		public int skillPointNumber = 20;
		public int evolutionPointNumber = 20;
        public int idTalentUnlocked = 0;
        public int lastIDLearnedNormal = -1;
		public int playerLevel = 0;
		public int expCurrent = 0;
		public int gem = 0;
		public int energyPoint = 0;

        public List<int> listIDTalentLearned = new();
        public SaveLevelData saveLevelData;

		internal bool IsHasLastSaved()
		{
			return !(saveLevelData == null || saveLevelData.mapId <= 0);
		}

		public Inventory inventory = new Inventory();

		#if UNITY_EDITOR
		[ValueDropdown("GetAllItems")]
		[FoldoutGroup("dev")]
		public string itemAdd;
		
		private static IEnumerable GetAllItems()
		{
			return GameDatabase.Instance.items.Select(x => new ValueDropdownItem(x.ID, x.ID));
		}
		[Button] 
		[FoldoutGroup("dev")]
		private void AddItem()
		{
			if(string.IsNullOrWhiteSpace(itemAdd)) return;
			var item = GameDatabase.Instance.GetItem<BaseItem>(itemAdd);
			if (item != null)
			{
				inventory.AddItem(item, 1);
			}
		}
		#endif
	}

}