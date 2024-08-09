using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

    public class QuickRewardPanel : MonoBehaviour
    {
        [SerializeField] Button energyBtn, adsBtn;
        [SerializeField] TextMeshProUGUI timeleftEnergy;

        DataSaveIdleReward dataSaveIdleReward;
        Inventory inventory;
        BaseItem energyItem;

        private void Awake()
        {
            dataSaveIdleReward = GameDatabase.Instance.playerDataVariable.Value.DataSaveIdleReward;
            inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
            energyItem = GameDatabase.Instance.energyItem;
        }

        private void OnEnable()
        {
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
            Debug.Log("Nhan reward");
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