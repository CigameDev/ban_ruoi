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
		[SerializeField] private Button nextBtn, previousBtn;
		[SerializeField] Image bgImage, rewardHolderImage;
		

		public void ShowNextButton(bool isShow)
		{
			nextBtn.gameObject.SetActive(isShow);
		}

        public void ShowPreviousButton(bool isShow)
		{
			previousBtn.gameObject.SetActive(isShow);
		}	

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
    }
	
}