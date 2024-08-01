using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZUnityIAP;
using static MaxSdkBase;

namespace SpaceShip.UI
{
	
	public class StarterPackPanel : MonoBehaviour
	{
		[SerializeField] private GameObject rewardSlotUI_StarterPack;
		[SerializeField] private Transform rewardHolder;
        [SerializeField] private TextMeshProUGUI priceText, priceRealText, discountText;
        [SerializeField] private Button claimButton;
        [SerializeField] private ListIAPItemVariable iaps;
        [SerializeField] private BaseItemNameConfig itemNameConfig;
        [SerializeField] private List<RewardSlotUI> rewardSlots;

        private ListReward reward;
        private IapRequirement requirement;



        private void Awake()
        {
            
        }

        private void Start()
        {
            SetUpReward_Requirement();
            SetText();

            claimButton.onClick.AddListener(OnclickClaim);
        }

        private void OnclickClaim()
        {
            if (requirement == null)
            {
                return;
            }
            if (requirement.IsMeetRequirement(null))
            {
                ClaimReward();
            }
        }

        public void ClaimReward()
        {
            requirement.FillRequirement(null, ShowRewardAction, null);
        }

        public void ShowRewardAction(bool value)
        {
            List<IReward> rewards = new List<IReward>();
            foreach (var r in reward.rewards)
            {
                if (r is PackageReward nestedPackageReward)
                {
                    rewards.AddRange(nestedPackageReward.ExtractRewards());
                }
                else
                {
                    rewards.Add(r);
                }
            }
           
            PopupInfoRewards popupInfo = new PopupInfoRewards
            {

                rewards = rewards,
                canMulti = true,
                saveType = RewardClaimTiming.Immediate
            };
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);

            if(value)
            {
                this.gameObject.SetActive(false);
            }    
        }

        private void SetUpReward_Requirement()
        {
            IAPItem iAPItem = iaps.Value.items.FirstOrDefault(x => x.key == GameConst.STARER_PACK);
            reward = new ListReward();
            if(iAPItem != null)
            {
                string rewardString = iAPItem.rewards;
                string[] rewardStringList = rewardString.Split('|');
                //foreach( var rw in rewardStringList )
                for(int i =0; i< rewardStringList.Length; i++)
                {
                    string[]rwPair = rewardStringList[i].Split(";");
                    BaseItem item = itemNameConfig.GetItemFromName(rwPair[0]);
                    int quantity = int.Parse(rwPair[1]);
                    if(item != null)
                    {
                        if(item is ItemPackage itemPackage)
                        {
                            PackageReward packageReward = new PackageReward();
                            packageReward.item = itemPackage;
                            packageReward.amount = quantity;
                            packageReward.extractByAmount = true;

                            rewardSlots[i].ShowPackageItem(packageReward);
                            reward.rewards.Add(packageReward);
                        }   
                        else
                        {
                            ItemInventoryReward inventoryReward = new ItemInventoryReward();
                            inventoryReward.item = item;
                            inventoryReward.amount = quantity;

                            rewardSlots[i].ShowBaseItem(inventoryReward);
                            reward.rewards.Add(inventoryReward);

                        }
                    }    
                }
            }    
            requirement = new IapRequirement();
            requirement.idIap = iAPItem.IdProduct;

            //Show Icon Reward
            for(int i = 0; i< rewardSlots.Count;i++)
            {
                if(i < reward.rewards.Count)
                {
                    rewardSlots[i].gameObject.SetActive(true);
                    
                }    
                else
                {
                    rewardSlots[i].gameObject.SetActive(false);

                }
            }    


        }    

        private void SetText()
        {
            if (requirement == null) return;
              
            priceText.text = IAPManager.instance.GetPriceStringById(requirement.idIap);
            priceRealText.text = IAPManager.instance.GetPriceRealStringById(requirement.idIap);
            float discount = IAPManager.instance.GetDiscountbyId(requirement.idIap);
            discountText.text = $"{discount *100}%";
        }

        private void OnDestroy()
        {
            claimButton.onClick.RemoveListener(OnclickClaim);

        }

    }
	
}