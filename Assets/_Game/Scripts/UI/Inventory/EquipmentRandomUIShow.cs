using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using SpaceShip.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class EquipmentRandomUIShow : MonoBehaviour,IShowItemInfoUI
	{
		public GameObject content;
		public TMP_Text quantity;
		public ImageSpritePicker[] rankTierImgPicker;
		public List<Image> icons;
		public Image iconSlotType;
		public Image imgEmpty;


		private EquipmentBlueprintItem _data;

	    public bool IsCanShowItem(BaseItem baseItem)
	    {
		    return baseItem is EquipmentBlueprintItem;
	    }

	    public void setData(BaseItem baseItem)
	    {
		    _data = baseItem as EquipmentBlueprintItem;

            var mainItem = _data;
            if (mainItem != null)
            {
                if (iconSlotType)
                {
	                iconSlotType.sprite = _data.characterEquipmentSlot.Icon;
                }

                foreach (var imgPicker in rankTierImgPicker)
                {
	                imgPicker.setFrameIndex(mainItem.rarity.itemRarityTier.level - 1);
                }
                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }
            }
	    }

	    public bool IsCanShowItem(SlotInventory slotInventory)
	    {
		    return  slotInventory.GetItem() is EquipmentBlueprintItem;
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