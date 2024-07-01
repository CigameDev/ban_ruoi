using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	public abstract class ItemDetailBasePanel : MonoBehaviour
	{
		[PropertyOrder(0)] public UIElement container;
		[PropertyOrder(1)] public TMP_Text nameItemText, descriptionText, categoryText;
		[PropertyOrder(2)] public Image icon;
		[PropertyOrder(2)]  public Image iconClass;

		public BaseItem BaseItem { get; set; }
		public BaseAbstractItem BaseAbstractItem { get; set; }
		public SlotInventory MainSlot { get; set; }

		public virtual void SetData(SlotInventory slot)
		{
			MainSlot = slot;
			var mainItem = slot.GetItem();
			BaseItem = mainItem;
			nameItemText.text = mainItem.Name;
			descriptionText.text = mainItem.Description;
			icon.sprite = mainItem.Icon;
			if (mainItem is CharacterEquipmentItem itemE)
			{
				iconClass.sprite = itemE.characterEquipmentSlot.Icon;
			}
			categoryText.text = mainItem.Name;
		}



		public virtual void SetData(BaseAbstractItem mainItem)
		{
			BaseAbstractItem = mainItem;
			nameItemText.text = mainItem.Name;
			descriptionText.text = mainItem.Description;
			icon.sprite = mainItem.Icon;
		}
	}
}