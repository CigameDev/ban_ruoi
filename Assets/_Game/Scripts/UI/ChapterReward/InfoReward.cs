using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static MaxSdkBase;

namespace SpaceShip.UI
{
	public class InfoReward : MonoBehaviour
	{
		private List<IReward> rewards = new();
		[SerializeField] List<VisualItem> visualItems;
		public void SetReward(List<IReward> rewards)
		{
			this.rewards = rewards;
		}

        private void OnEnable()
        {
            ShowReward();
        }

		private void ShowReward()
		{
			for(int i =0;i< visualItems.Count;i++)
			{
				if(i <  rewards.Count)
				{
					if (rewards[i] is ItemInventoryReward _reward)
					{
                        visualItems[i].gameObject.SetActive(true);
                        visualItems[i].ShowAmountText(true, _reward.amount);
                        Sprite icon = _reward.item.GetIcon("Default");
                        if (icon != null)
                        {
                            visualItems[i].SetIconItem(icon);
                        }
                        Sprite bgIcon = _reward.item.GetIcon("BG_1");
                        if (bgIcon != null)
                        {
                            visualItems[i].SetBgItem(bgIcon);
                        }
                    }
					//visualItems[i].show();
                }
				else
				{
					visualItems[i].gameObject.SetActive(false);
				}	
			}
		}
		private void HideAllVisualReward()
		{
			for(int i =0;i< visualItems.Count;i++)
			{
				visualItems[i].gameObject.SetActive(false);
			}	
		}	
        private void OnDisable()
        {
            rewards.Clear();
			HideAllVisualReward();
        }
    }
	
}