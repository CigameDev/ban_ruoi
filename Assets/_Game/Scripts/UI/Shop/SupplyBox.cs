using Facebook.Unity;
using ScriptableObjectArchitecture;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class SupplyBox : MonoBehaviour
	{
		[SerializeField] TextMeshProUGUI freeTime;
		[SerializeField] TextMeshProUGUI insuranceText;
        [SerializeField] RectTransform  claimer_Alter;
		[SerializeField] GameObject buttonAds;
		[HideInInspector] public bool isShowAds;
		[HideInInspector]public double cooldown;
		[SerializeField] IntVariable epicBoxRemainPity;
		[SerializeField] IntVariable keyVariable;
		[SerializeField]
		ModifyRankExtractSO modifyRankExtractSO;


        [SerializeField] bool isEpic;
		private Vector2 hideAds = new Vector2(0, 0);
		private Vector2 showAds = new Vector2(84, 0);
		
		private void Start ()
		{
			if(isEpic)
			{
				insuranceText.gameObject.SetActive(true);
				int value = modifyRankExtractSO.Remain;
                insuranceText.text = $"Guaranteed <color=#BA2AAE>Epic</color> Equipment After <color=#FFD700><size=150%>{value}</color>";
            }
            else
			{
				insuranceText.gameObject.SetActive(false)
;			}	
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
			int seconds = (int)(cooldown - hour *3600 -minutes *60);
			freeTime.text = $"Free in {hour:D2}:{minutes:D2}:{seconds:D2}";

			if(cooldown <=0)
			{
				ShowAdsIcon(true);
			}	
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
        public void InsuranceText()
		{
			if(isEpic)
			{
                insuranceText.text = $"Guaranteed <color=#BA2AAE>Epic</color> Equipment After <color=#FFD700><size=150%>{epicBoxRemainPity.Value}</color>";

            }
        }

		
    }
	
}