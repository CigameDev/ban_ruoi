using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class ItemPackageUIDisplay : MonoBehaviour, IShowItemInfoUI
    {
        public List<ItemPackage> allowItemPackages;
        public GameObject content;

        public TMP_Text quantity;

        // public ImageSpritePicker[] rankTierImgPicker;
        public List<Image> icons;
        public Image iconSlotType;
        public Image bgSlot;
        public Image mainBg;
        public Image imgEmpty;


        private ItemPackage _data;

        public bool IsCanShowItem(BaseItem baseItem)
        {
            return allowItemPackages.Contains(baseItem as ItemPackage);
        }

        public void setData(BaseItem baseItem)
        {
            _data = baseItem as ItemPackage;

            var mainItem = _data;
            if (mainItem != null)
            {
                if (iconSlotType)
                {
                    iconSlotType.sprite = _data.GetIcon("slotType");
                }

                if (mainBg)
                {
                    mainBg.sprite = _data.GetIcon("rewardBg");
                }

                if (bgSlot)
                {
                    bgSlot.sprite = _data.GetIcon("bgSlotType");
                    bgSlot.gameObject.SetActive(bgSlot.sprite != null);
                }

                // foreach (var imgPicker in rankTierImgPicker)
                // {
                //     imgPicker.setFrameIndex(mainItem.rarity.itemRarityTier.level - 1);
                // }

                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }
            }
        }

        public bool IsCanShowItem(SlotInventory slotInventory)
        {
            return IsCanShowItem(slotInventory.GetItem());
        }

        public void setData(SlotInventory slotInventory)
        {
            bool showEmpty = slotInventory.Empty && !slotInventory.Preview;

            content.gameObject.SetActive(!showEmpty);
            if (imgEmpty != null) imgEmpty.enabled = showEmpty;
            if (showEmpty)
            {
                return;
            }

            setData(slotInventory.GetItem());

            if (quantity)
            {
                quantity.text = $"x{slotInventory.quantity}";
            }
        }

        public void Hide()
        {
            content.gameObject.SetActive(false);
        }

        public void Show()
        {
            content.gameObject.SetActive(true);
        }
    }
}