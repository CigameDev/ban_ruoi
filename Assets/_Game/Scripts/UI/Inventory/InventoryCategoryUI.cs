using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	[System.Serializable]
	public class CategoryInfo
	{
		public CharacterEquipmentSlot categoryItem;
		public string categoryName;
		public Sprite icon;
		public bool IsAll { get; set; }
	}

	public class InventoryCategoryUI : BaseItem<CategoryInfo>
	{
		public Image icon;
		public TMP_Text nameTab;

		public override void setData(CategoryInfo data)
		{
			base.setData(data);
			var textAll = I2.Loc.LocalizationManager.CurrentLanguageCode == "vi" ? "Tất cả" : "All";
			nameTab.text = data.IsAll ? textAll : (string.IsNullOrEmpty(data.categoryName) ? data.categoryName : data.categoryItem.Name);
			if (data.IsAll)
			{
				nameTab.gameObject.SetActive(true);
			}

			if (!data.IsAll)
				icon.sprite = data.icon ? data.icon : data.categoryItem.Icon;
			icon.gameObject.SetActive(!data.IsAll);
		}
	}
}