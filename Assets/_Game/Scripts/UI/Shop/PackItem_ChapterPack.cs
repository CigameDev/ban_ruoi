using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class PackItem_ChapterPack : PackItem
	{
		[SerializeField] private TextMeshProUGUI priceRealText;
		[SerializeField] private TextMeshProUGUI discountText;
		[SerializeField] Image bgImage, rewardHolderImage,borderImage;
		

		public void SetBgImage(Sprite sprite)
		{
			if(bgImage != null && sprite != null)
			{
				bgImage.sprite = sprite;
			}	
		}	

		public void SetRewardHolderImage(Sprite sprite)
		{
			if(rewardHolderImage != null && sprite != null)
			{
				rewardHolderImage.sprite = sprite;
			}	
		}	

		public void SetBorderImage(Sprite sprite)
		{
			if(borderImage != null && sprite != null)
			{
				borderImage.sprite = sprite;
			}
		}

		public void SetDiscountText(float discount)
		{
			discountText.text = $"{discount*100}%";
		}	
		
    }
	
}