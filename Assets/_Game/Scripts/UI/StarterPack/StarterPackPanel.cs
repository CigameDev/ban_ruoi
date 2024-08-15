using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZUnityIAP;

namespace SpaceShip.UI
{

    public class StarterPackPanel : MonoBehaviour
	{
		[SerializeField] private GameObject rewardSlotUI_StarterPack;
		[SerializeField] private Transform rewardHolder;
        [SerializeField] private TextMeshProUGUI priceText, priceRealText, discountText;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private Button claimButton,closeButton;
        [SerializeField] private ListIAPItemVariable iaps;
        [SerializeField] private BaseItemNameConfig itemNameConfig;
        [SerializeField] private List<RewardSlotUI> rewardSlots;
        [SerializeField] GameEvent eventHideNotiStarterPackBtn, eventActiveVibrateStarterPackBtn, eventHideStarterPackBtn;

        private ListReward reward;
        private IapRequirement requirement;
        private double totalSeconds =0;
        private bool isCooldown;



        private void Awake()
        {
            
        }


        private void OnEnable()
        {
            totalSeconds = GameDatabase.Instance.playerDataVariable.Value.StarterPackDataSave.GetSecondsRemain();
            isCooldown = totalSeconds > 0f;
        }
        private void Start()
        {
            GameDatabase.Instance.playerDataVariable.Value.StarterPackDataSave.autoShow = false;
            GameDatabase.Instance.playerDataVariable.Raise();

            SetUpReward_Requirement();
            SetText();

            claimButton.onClick.AddListener(OnclickClaim);
            closeButton.onClick.AddListener(OnclickCloseBtn);

           
        }


        private void Update()
        {
            ShowCooldown();
        }

        private void ShowCooldown()
        {
            if (!isCooldown) return;
            if(totalSeconds <=0)
            {
                GameDatabase.instance.playerDataVariable.Value.StarterPackDataSave.isTimeOut = true;
                GameDatabase.instance.playerDataVariable.Raise();
                this.gameObject.SetActive(false);
                isCooldown = false;
                return;
            }    
            else
            {
                int days = (int)(totalSeconds / 86400);
                int hours = (int)((totalSeconds % 86400) / 3600);
                int minutes = (int)((totalSeconds % 3600) / 60);
                int seconds = (int)(totalSeconds % 60);

                string times;
                if(days > 0)
                {
                    times = string.Format("{0}d {1:D2}:{2:D2}:{3:D2}", days, hours, minutes, seconds);
                }    
                else
                {
                    times = string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);
                }
                cooldownText.text = times;
                totalSeconds -= Time.deltaTime;

            }    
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
            if(value)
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
                GameDatabase.Instance.playerDataVariable.Value.StarterPackDataSave.IsPurchased = true;
                GameDatabase.Instance.playerDataVariable.Raise();
                eventHideStarterPackBtn?.Raise();
                this.gameObject.SetActive(false);
            }
        }

        private void SetUpReward_Requirement()
        {
            IAPItem iAPItem = iaps.Value.items.FirstOrDefault(x => x.packID == GameConst.STARER_PACK);
            reward = new ListReward();
            if(iAPItem != null)
            {
                string rewardString = iAPItem.rewards;
                string[] rewardStringList = rewardString.Split('|');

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
            closeButton.onClick.RemoveListener(OnclickCloseBtn);

        }

        private void OnclickCloseBtn()
        {
            eventHideNotiStarterPackBtn?.Raise();
            eventActiveVibrateStarterPackBtn?.Raise();
            this.gameObject.SetActive(false);
        }
    }
	
}