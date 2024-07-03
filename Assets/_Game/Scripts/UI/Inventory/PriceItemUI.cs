using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

	public class PriceItemUI : BaseItem<PriceInfo>
	{
		public Image icon;
		public TMP_Text price;
		public Color normalColor, notEnoughMoney;
        
		public override void setData(PriceInfo data)
		{
			base.setData(data);
			icon.sprite = data.item.Icon;
			
			// price.text = $"{((int)data.existItem).convertMoneyAndAddDot()}/{((int)data.quantity).convertMoneyAndAddDot()}" ;
			price.text = $"{StringUtils.convertMoneyAndAddText((int)data.existItem)}/{StringUtils.convertMoneyAndAddText((int)data.quantity)}" ;
			price.color = data.existItem >= data.quantity ? normalColor : notEnoughMoney;
		}
	}

}