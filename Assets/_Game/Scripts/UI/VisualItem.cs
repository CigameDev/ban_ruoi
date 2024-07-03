using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class VisualItem : UIElement
	{
		[SerializeField] Image iconItem;
		[SerializeField] Image bgItem;
		[SerializeField] Image equipmentTypeBg;
		[SerializeField] Image equipmentTypeIcon;
		[SerializeField] TextMeshProUGUI amountText;
		[SerializeField] GameObject tier;
		[SerializeField] RectTransform bgRect;

        private void OnEnable()
        {
           
        }

        private void Start()
        {
			//bgRect.localScale = Vector2.zero;
        }
        public void SetIconItem(Sprite sprite)
		{
			if(iconItem)
			{
                iconItem.sprite = sprite;
            }
        }	

		public void SetBgItem(Sprite sprite)
		{
			if(bgItem)
            {
                bgItem.sprite = sprite;
            }
        }

		public void ShowEquipmentType(bool isShow,Sprite equipmentTypeBgSprite = null,Sprite equipmentTypeIconSprite = null)
		{
			if(!isShow)
			{
				equipmentTypeBg.gameObject.SetActive(false);
				return;
			}
			else
			{
                equipmentTypeBg.gameObject.SetActive(true);
				if(equipmentTypeBgSprite)
				{
					equipmentTypeBg.sprite = equipmentTypeBgSprite;
				}	
				if(equipmentTypeIconSprite)
				{
					equipmentTypeIcon.sprite = equipmentTypeIconSprite;
				}	
            }
        }	

		public void ShowAmountText(bool isShow,int value  =1)
		{
			if(!isShow)
			{
                amountText.gameObject.SetActive(false);
            }	
			else
			{
                amountText.gameObject.SetActive(true);
				amountText.text = $"x{value}";
            }
        }	
	}
	
}