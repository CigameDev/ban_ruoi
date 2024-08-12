using I2.Loc;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static EasyLayoutNS.EasyLayoutFlexSettings;

namespace SpaceShip.UI
{

    public class QuickRewardPanel : MonoBehaviour
    {
        [SerializeField] Button energyBtn, adsBtn;
        [SerializeField] TextMeshProUGUI timeleftEnergy;
        [SerializeField]
        IdleRewardsDataVariable idleRewardsDataVariable;
        [SerializeField] List<RewardSlotUI> rewardSlotUIs;


        DataSaveIdleReward dataSaveIdleReward;
        Inventory inventory;
        BaseItem energyItem;
        List<IReward> rewards = new();

        private void Awake()
        {
            dataSaveIdleReward = GameDatabase.Instance.playerDataVariable.Value.DataSaveIdleReward;
            inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
            energyItem = GameDatabase.Instance.energyItem;
        }

        private void OnEnable()
        {
            VisualReward();

            if (dataSaveIdleReward.IsResetQuickRewardRemaining())
            {
                GameDatabase.instance.playerDataVariable.Raise();
            }
            UpdateVisualButton();
            energyBtn.onClick.AddListener(OnClickEnergyBtn);
            adsBtn.onClick.AddListener(OnClickAdsBtn);
        }

        private void OnClickEnergyBtn()
        {
            if (inventory.GetQuantity(energyItem) >= 15)
            {
                dataSaveIdleReward.remainingEnergy--;
                inventory.RemoveItem(energyItem, 15);
                GetReward();
                UpdateVisualButton();
                GameDatabase.instance.playerDataVariable.Raise();

            }
            else
            {
                NotiPanel.instance.SpawnNotiI2(GameConst.NOT_ENOUGH_ENERGY);
            }

        }

        private void GetReward()
        {
            //if (this.rewards == null || this.rewards.Count == 0) return;
            //List<IReward>extractReward = LogicUtils.GetRewardExtracts(this.rewards);
            //PopupInfoRewards popupInfo = new PopupInfoRewards
            //{
            //    rewards = extractReward,
            //    canMulti = true,
            //    saveType = RewardClaimTiming.Immediate
            //};
            //GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);

            var rewards = new List<IReward>();

            LogicUtils.ExtractRewards(rewards, idleRewardsDataVariable.GetCurrentQuickRewardConfig().Cast<IReward>().ToList());
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(new PopupInfoRewards()
            {
                rewards = rewards,
                saveType = RewardClaimTiming.Immediate,
            });
        }

        private void OnClickAdsBtn()
        {
            GameGlobalManager.ShowRewardAdsProxy("QuickRerward", () => { ReceiRewardAds(); }, AdsNoReady, AdsNoReady);
        }

        private void ReceiRewardAds()
        {
            dataSaveIdleReward.remainingAds--;
            GetReward();
            UpdateVisualButton();
            GameDatabase.instance.playerDataVariable.Raise();
        }

        private void AdsNoReady()
        {
            NotiPanel.instance.SpawnNotiI2("HomeUI/RewardAds_NoReady");
        }    

        private void VisualReward()
        {
            rewards = idleRewardsDataVariable.GetCurrentQuickRewardConfig();
            for(int i =0;i< rewardSlotUIs.Count;i++)
            {
                if(i < rewards.Count)
                {
                    rewardSlotUIs[i].gameObject.SetActive(true);
                    if (rewards[i] is ItemInventoryReward itemInventoryReward)
                    {
                        rewardSlotUIs[i].ShowBaseItem(itemInventoryReward);
                    }
                    else if (rewards[i] is PackageReward packageReward)
                    {
                        rewardSlotUIs[i].ShowPackageItem(packageReward);
                    }
                }
                else
                {
                    rewardSlotUIs[i].gameObject.SetActive(false);
                }
            }    
        }
        private void UpdateVisualButton()
        {
            int remainAds = dataSaveIdleReward.remainingAds;
            int remainEnergy = dataSaveIdleReward.remainingEnergy;
            if (remainAds == 0 && remainEnergy == 0)
            {
                this.gameObject.SetActive(false);
            }
            if (remainAds > 0)
            {
                adsBtn.gameObject.SetActive(true);

            }
            else
            {
                adsBtn.gameObject.SetActive(false);
            }

            if (remainEnergy > 0)
            {

                energyBtn.gameObject.SetActive(true);
                timeleftEnergy.text = $"Remaining: {remainEnergy}";
                timeleftEnergy.text = $"{LocalizationManager.GetTranslation(GameConst.TIME_REMAIN)}: {remainEnergy}";
            }
            else
            {
                energyBtn.gameObject.SetActive(false);
            }

        }

        private void OnDisable()
        {
            energyBtn.onClick.RemoveListener(OnClickEnergyBtn);
            adsBtn.onClick.RemoveListener(OnClickAdsBtn);
        }
    }

}