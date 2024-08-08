using AudioManager;
using MoreMountains.Tools;
using SpaceShip.Core;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZUnityIAP;

namespace SpaceShip.UI
{
    public class RewardClaimer : MonoBehaviour, MMEventListener<IDProductValue>
    {
        public IRequirement requirement;
        public IReward reward;

        protected List<IReward> rewardsExtract;
        
        [SerializeField] protected Button btnRequire;
        [SerializeField] protected Image iconItem;
        [SerializeField] protected TextMeshProUGUI itemText;
        [SerializeField] protected TextMeshProUGUI actionText;
        [SerializeField] protected TextMeshProUGUI priceRealText;
        [SerializeField] protected PackItem packItem;

        protected void OnEnable()
        {
            MMEventManager.TriggerEvent(new IDProductValue());
        }
        protected virtual void Start()
        {
            btnRequire.onClick.AddListener(OnClickButtonRequire);

        }

        protected void OnClickButtonRequire()
        {
            if (requirement == null)
            {
                return;
            }
            ClaimReward();
        }
        public void ClaimReward()
        {
            if (reward is PackageReward packageReward)
            {
                rewardsExtract = packageReward.ExtractRewards();
            }
            requirement.FillRequirement(null, VisualAfterPurchase, OnFailed);
        }
        private void OnFailed()
        {
            if(packItem.packType == PackType.GoldStore)
            {
                if(GetActiveRequirement(requirement) is ItemInventoryRequirement inventoryRequirement)
                {
                    NotiPanel.instance.SpawnNotiI2(GameConst.NOT_ENOUGH_GEM);
                }
            }    
        }
        public void SetRequirement(IRequirement rq)
        {
            this.requirement = rq;
            this.requirement?.RegisterMeetRequireChanged(ShowVisualRequirement);
            ShowVisualRequirement();

            if(this.requirement is IapRequirement ap && priceRealText)
            {
                priceRealText.text = IAPManager.instance.GetPriceRealStringById(ap.idIap);
            }
        }

        public void SetReward(IReward rw)
        {
            this.reward = rw;
        }

        public virtual void ShowVisualRequirement()
        {
            VisualByRequirement();
        }
        public virtual void PerformRewardAction()
        {
            List<IReward> rewards = new List<IReward>();
            List<IReward> rewardsDouble = null;
            if (reward is PackageReward packageReward)
            {
                rewards.AddRange(packageReward.ExtractRewards());
            }
            else if(reward is ListReward listReward)
            {
                foreach( var r in listReward.rewards)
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
            }    
            else
            {
                rewards.Add(reward);
            }

            if (packItem != null)
            {
                if (packItem is PackItem_ChapterPack packItem_ChapterPack)
                {
                    ChapterPackGroup chapterPackGroup = this.gameObject.GetComponentInParent<ChapterPackGroup>();
                    if (chapterPackGroup != null)
                    {
                        chapterPackGroup.RemoveCurrentPackItem();
                        string packId = packItem.GetPackId();
                        GameDatabase.Instance.playerDataVariable.Value.ChapterPackDataSave.AddId(packId);
                        GameDatabase.Instance.playerDataVariable.Raise();
                    }
                }
                else if (packItem.packType == PackType.GemStore)
                {
                    packItem.ShowBonusGemPack(false);
                    if(!GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.CheckPurchasedById(packItem.GetPackId()))
                    {
                        rewardsDouble = new();
                        foreach(var r in rewards)
                        {
                            IReward rewardClone = r.Clone();
                            rewardsDouble.Add(rewardClone);
                            if(rewardClone is ItemInventoryReward itemReward)
                            {
                                itemReward.amount *= 2;
                            }    
                        }
                    }    
                    GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.AddId(packItem.GetPackId());
                    GameDatabase.Instance.playerDataVariable.Raise();
                }
                else if(packItem.packType == PackType.GoldStore)
                {
                    IRequirement rq = GetActiveRequirement(requirement);
                    if(!(rq is FreeRequirement))
                    {
                        packItem.ShowNotiGoldPack(false);
                    }    
                         
                }    
            }

            PopupInfoRewards popupInfo = new PopupInfoRewards
            {
                rewards = rewardsDouble != null? rewardsDouble : rewards,
                canMulti = true,
                saveType = RewardClaimTiming.Immediate
            };
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);
        }
        public void VisualAfterPurchase(bool value)
        {
            ShowVisualRequirement();
            PerformRewardAction();
        }

        protected virtual void SetTextAction()
        {
            if (actionText != null && requirement != null)
            {
                actionText.text = requirement.GetTextCost();
            }
        }
        protected virtual void SetTextIcon()
        {
            if (itemText != null && requirement != null)
            {
                itemText.text = requirement.GetTextCost();
            }
        }

        protected virtual void VisualByRequirement()
        {
            IRequirement rq = GetActiveRequirement(this.requirement);
            if(rq != null)
            {
                Debug.Log("Requirement " + rq + "    " + rq.ToString());
            }
            Sprite spriteItem = null;
            if(rq != null)
            {
                spriteItem = requirement.GetIcon();
            }

            if (spriteItem != null)
            {
                if (iconItem != null)
                {
                    iconItem.gameObject.SetActive(true);
                    iconItem.sprite = spriteItem;
                }
                if (itemText != null)
                {
                    itemText.gameObject.SetActive(true);
                    SetTextIcon();
                }
                actionText?.gameObject.SetActive(false);
            }
            else
            {
                iconItem?.gameObject.SetActive(false);
                itemText?.gameObject.SetActive(false);
                if(actionText != null)
                {
                    actionText.gameObject.SetActive(true);
                    SetTextAction();
                }
            }
        }

        protected IRequirement GetActiveRequirement(IRequirement _requirement)
        {
            if (_requirement is FreeRequirement || _requirement is RewardAdsRequirement || _requirement is ItemInventoryRequirement) return _requirement;

            if (_requirement is AlterRequirement alter)
            {
                return GetActiveRequirement(alter.GetActiveRequirement());
            }
            else if (_requirement is RequirementOptions options)
            {
                return GetActiveRequirement(options.GetActiveRequirement());
            }
            return null;
        }

        protected void OnDisable()
        {
            MMEventManager.RemoveListener<IDProductValue>(this);


        }
        protected void OnDestroy()
        {
            requirement?.UnRegisterMeetRequireChanged(ShowVisualRequirement);
            btnRequire.onClick.RemoveListener(OnClickButtonRequire);
        }

        public void OnMMEvent(IDProductValue eventType)
        {
            string productID = eventType.productID;
            //if (requirement is IapRequirement iapRequirement && iapRequirement.idIap == productID)
            //{
            //    if (packItem != null)
            //    {
            //        if (packItem is PackItem_ChapterPack packItem_ChapterPack)
            //        {
            //            ChapterPackGroup chapterPackGroup = this.gameObject.GetComponentInParent<ChapterPackGroup>();
            //            if (chapterPackGroup != null)
            //            {
            //                chapterPackGroup.RemoveCurrentPackItem();
            //                string packId = packItem.GetPackId();
            //                GameDatabase.Instance.playerDataVariable.Value.ChapterPackDataSave.AddId(packId);
            //                GameDatabase.Instance.playerDataVariable.Raise();
            //            }
            //        }
            //        else if (packItem.packType == PackType.GemStore)
            //        {
            //            packItem.ShowBonusGemPack(false);
            //            if (!GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.CheckPurchasedById(packItem.GetPackId()))
            //            {
            //                GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.AddId(packItem.GetPackId());
            //                GameDatabase.Instance.playerDataVariable.Raise();
            //            }
            //        }
            //    }
            //}
        }
    }

}