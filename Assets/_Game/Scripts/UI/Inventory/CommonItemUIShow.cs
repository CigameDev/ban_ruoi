using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using SpaceShip.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class CommonItemUIShow : MonoBehaviour, IShowItemInfoUI
    {
        public GameObject content;
        public TMP_Text quantity;
        public List<Image> icons;
        public List<Image> backgrounds;
        public Image imgEmpty;


        private BaseItem _data;

        public bool IsCanShowItem(BaseItem baseItem)
        {
            return true;
        }

        public void setData(BaseItem baseItem)
        {
            _data = baseItem;

            var mainItem = _data;
            if (mainItem != null)
            {
                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }

                var bg = mainItem.GetIcon("BG_1");
                if (bg != null)
                {
                    foreach (var icon in backgrounds)
                    {
                        icon.sprite = mainItem.Icon;
                    }
                }
            }

            content.gameObject.SetActive(true);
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
                quantity.text = $"x{StringUtils.convertMoneyAndAddText(slotInventory.quantity)}";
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