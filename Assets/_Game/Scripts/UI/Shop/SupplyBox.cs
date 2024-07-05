using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class SupplyBox : MonoBehaviour
	{
		[SerializeField] TextMeshProUGUI freeTime;
		[SerializeField] RectTransform  claimer_Alter;
		[SerializeField] GameObject buttonAds;
		[HideInInspector] public bool isShowAds;
		[HideInInspector]public double cooldown;

		private Vector2 hideAds = new Vector2(0, 0);
		private Vector2 showAds = new Vector2(84, 0);
		
		private void Start ()
		{

		}

        private void Update()
        {
			if (isShowAds)
			{
				return;
			}	
			UpdateCoolDown();
        }
		public void UpdateCoolDown()
		{
			cooldown -= Time.deltaTime;
			int hour = (int)(cooldown / 3600);
            int minutes = (int)((cooldown % 3600) / 60);
			freeTime.text = $"Free Timer:{hour}h{minutes}m";

			if(cooldown <=0)
			{
				ShowAdsIcon(true);
			}	
        }	
		public void ShowFreeTime(bool isShow)
		{
			freeTime.gameObject.SetActive(isShow);
		}	
		public void ShowAdsIcon(bool isShow)
		{
			isShowAds = isShow;
			if(isShow)
			{
				buttonAds.gameObject.SetActive(true);
				freeTime.gameObject.SetActive(false);
				claimer_Alter.anchoredPosition = showAds;
			}
			else
			{
				buttonAds.gameObject.SetActive(false);
                freeTime.gameObject.SetActive(true);
                claimer_Alter.anchoredPosition = hideAds;
            }	
		}	
    }
	
}