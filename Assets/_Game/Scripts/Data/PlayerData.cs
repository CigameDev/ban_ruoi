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

		public DataSaveMap dataMap;
		public DataTalentTree dataTalent;
		public DataCurrency dataCurrency;

        public SaveLevelData saveLevelData;
        public Inventory Inventory => inventory;

        internal bool IsHasLastSaved()
		{
            return !(saveLevelData == null || saveLevelData.mapId <= 0 || saveLevelData.isRevivePopup);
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