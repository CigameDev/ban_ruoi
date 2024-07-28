using EazyEngine.UI;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class RewardSlotUI :UIElement
	{
		public VisualItem visualItem;
		public EquipmentUIShow equipmentUIShow;


		public void ShowEquipment(SlotInventory slot = null)
		{
            if (slot != null)
            {
                visualItem.gameObject.SetActive(false);
                equipmentUIShow.gameObject.SetActive(true);
                var itemData = (slot.dataExtend as ItemInstance);
                equipmentUIShow?.SetData(new EquipmentInfoUI()
                {
                    equipmentItem = slot.GetItem() as CharacterEquipmentItem,
                    level = itemData?.Level ?? 0,
                    mode = EquipmentInfoShowMode.Inventory,
                    isEquip = itemData?.IsEquip ?? false,
                    rarity = itemData?.ItemRarity,
                    empty = false,
                });
            }
        }	

        public void ShowBaseItem(ItemInventoryReward itemInven = null)
        {
            if(itemInven != null && visualItem != null)
            {
                visualItem.gameObject.SetActive(true);
                equipmentUIShow.gameObject.SetActive(false);
                visualItem.ShowAmountText(true, itemInven.amount);
                Sprite icon = itemInven.item.GetIcon("Default");
                if (icon != null)
                {
                    visualItem.SetIconItem(icon);
                }
                Sprite bgIcon = itemInven.item.GetIcon("BG_1");
                if (bgIcon != null)
                {
                    visualItem.SetBgItem(bgIcon);
                }
            }
        }

        public void ShowPackageItem(PackageReward itemPackage = null)
        {
            if (itemPackage != null && visualItem != null)
            {
                visualItem.gameObject.SetActive(true);
                equipmentUIShow.gameObject.SetActive(false);
                visualItem.ShowAmountText(true, itemPackage.amount);
                Sprite icon = itemPackage.item.GetIcon("Default");
                if (icon != null)
                {
                    visualItem.SetIconItem(icon);
                }
                Sprite bgIcon = itemPackage.item.GetIcon("BG_1");
                if (bgIcon != null)
                {
                    visualItem.SetBgItem(bgIcon);
                }
            }
        }
    }
	
}