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
		

		public void ShowNextButton(bool isShow)
		{
			nextBtn.gameObject.SetActive(isShow);
		}

        public void ShowPreviousButton(bool isShow)
		{
			previousBtn.gameObject.SetActive(isShow);
		}	
    }
	
}