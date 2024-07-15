using Facebook.Unity;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static EasyLayoutNS.EasyLayoutFlexSettings;
using static MaxSdkBase;

namespace SpaceShip.UI
{
	
	public class ShowRewardChapterReward : MonoBehaviour
	{
		private List<IReward> listReward;
        private List<VisualItem> visualItems = new();
        [SerializeField] Transform rewardHolder;
        [SerializeField] GameObject visualItemPrefab;
        [SerializeField] Button closeButton;
        [SerializeField] GameObject closeText;

        private void OnEnable()
        {
            SpawnVisualItemReward();
            StartCoroutine(IEShowReward());
        }
        private void Start()
        {
            closeButton.onClick.AddListener(OnClickClose);
        }

        private void OnClickClose()
        {
            this.gameObject.SetActive(false);
        }

        public void SetReward(List<IReward> rewards)
        {
            this.listReward = rewards;
        }
        private void SpawnVisualItemReward()
        {
            Debug.Log(listReward.Count + "List Reward");
            for(int i =0;i < listReward.Count;i++)
            {
                if (listReward[i] is ItemInventoryReward _reward)
                {
                    if(i < visualItems.Count)
                    {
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
                    else
                    {
                        var obj = Instantiate(visualItemPrefab, rewardHolder);
                        obj.SetActive(true);
                        VisualItem visualItem = obj.GetComponent<VisualItem>();
                        visualItems.Add(visualItem);
                        visualItem.ShowAmountText(true, _reward.amount);
                        Sprite icon = _reward.item.GetIcon("Default");
                        if (icon != null)
                        {
                            visualItem.SetIconItem(icon);
                        }
                        Sprite bgIcon = _reward.item.GetIcon("BG_1");
                        if (bgIcon != null)
                        {
                            visualItem.SetBgItem(bgIcon);
                        }
                    }    
                }
            }    
        }
        private IEnumerator IEShowReward()
        {
            yield return new WaitForSeconds(0.25f);

            for (int i = 0; i < listReward.Count; i++)
            {
                visualItems[i].show();
                yield return new WaitForSeconds(0.25f);
            }
            closeText.SetActive(true);
        }

        private void HideAllItem()
        {
            for(int i =0;i< visualItems.Count;i++)
            {
                visualItems[i].gameObject.SetActive(false);
            }

            closeText.SetActive(false);
        }
        private void OnDisable()
        {
            HideAllItem();
        }

        

        private void OnDestroy()
        {
            closeButton.onClick.RemoveListener(OnClickClose);

        }
    }
	
}