using I2.Loc;
using SpaceShip.Core;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{

    public class PackItem : MonoBehaviour
	{
        [SerializeField]protected TextMeshProUGUI packName;
        [SerializeField] protected TextMeshProUGUI amountReward;
        [SerializeField] protected TextMeshProUGUI bonusAmount;
        [SerializeField] protected GameObject bonusImage;
        [SerializeField] protected GameObject noti;
        [SerializeField] protected RewardClaimer rewardClaimer_1;
        [SerializeField] protected List<RewardSlotUI> rewardSlotUIs;
        public PackType packType = PackType.None;
        public IRequirement requirement;
        protected Pack pack;
        protected IReward reward;

        private void Start()
        {
            LocalizationManager.OnLocalizeEvent += UpdateNamePackI2;
        }

        private void OnDestroy()
        {
            LocalizationManager.OnLocalizeEvent -= UpdateNamePackI2;
        }
        public void SetPack(Pack pack)
        {
            if(pack == null) return;
            CheckResetShopGoldDayRequirement(pack.requirement);
            string namePack = I2.Loc.LocalizationManager.GetTranslation("Shop/" + pack.idPack);
            this.pack = pack;
            UpdateNamePackI2();
            this.reward = pack.rewards;
            if (reward is ItemInventoryReward _reward)
            {
                amountReward.text = _reward.GetText();
            }
            else if (reward is ListReward listReward && rewardSlotUIs != null)
            {
                for(int i =0; i< rewardSlotUIs.Count; i++)
                {
                    if(i < listReward.rewards.Count)
                    {
                        rewardSlotUIs[i].gameObject.SetActive(true);
                        if (listReward.rewards[i] is ItemInventoryReward itemInventoryReward)
                        {
                            rewardSlotUIs[i].ShowBaseItem(itemInventoryReward);
                        }
                        else if(listReward.rewards[i] is PackageReward packageReward)
                        {
                            rewardSlotUIs[i].ShowPackageItem(packageReward);

                        }
                        else
                        {

                        }    

                    }
                    else
                    {
                        rewardSlotUIs[i].gameObject.SetActive(false);
                    }    
                }
            }    
            requirement = this.pack.requirement;
            SetRewardClaimer();

            if(packType == PackType.GemStore)
            {
                if(!GameDatabase.instance.playerDataVariable.Value.GemShopDataSave.CheckPurchasedById(this.pack.idPack))
                {
                    if (bonusImage != null &&bonusAmount != null && reward is ItemInventoryReward itemReward)
                    {
                        ShowBonusGemPack(true);
                        bonusAmount.text = $"+{itemReward.amount}";
                    }
                }    
            }    
            else if(packType == PackType.GoldStore)
            {
                if(requirement is RequirementOptions requirementOptions && requirementOptions.GetActiveRequirement() is FreeRequirement)
                {
                    ShowNotiGoldPack(true);
                }    
            }
        }    

        protected virtual void SetRewardClaimer()
        {
            rewardClaimer_1.SetReward(reward);
            rewardClaimer_1.SetRequirement(requirement);
        }

        protected void UpdateNamePackI2()
        {
            if(this.pack == null) return;
            string namePack = I2.Loc.LocalizationManager.GetTranslation(GameConst.SHOP + this.pack.idPack);
            if(packName)
            {
                packName.text = !string.IsNullOrEmpty(namePack) ? namePack : this.pack.packName;
            }    
        }    

        public string GetPackId()
        {
            string result = "";
            if(pack != null)
            {
                result = pack.idPack;
            }    
            return result;
        }    

        public void ShowBonusGemPack(bool isShow)
        {
            if(bonusImage!= null)
            {
                bonusImage.SetActive(isShow);
            }
        }    

        public void ShowNotiGoldPack(bool isShow)
        {
            if(noti != null)
            {
                noti.SetActive(isShow);
            }    
        }    

        private void CheckResetShopGoldDayRequirement(IRequirement requirement)
        {
            if (packType != PackType.GoldStore) return;
            if (!(requirement is RequirementOptions)) return;
            if(GameDatabase.Instance.playerDataVariable.Value.DataResetShop.IsReset())
            {
                requirement.Reset();
                GameDatabase.Instance.playerDataVariable.Raise();
            }


        }    
    }

    public enum PackType
    {
        None = 0,
        ChapterPack,
        DailyShop,
        DrawEvent,
        SupplyBox,
        GoldStore,
        GemStore
    }
	
}