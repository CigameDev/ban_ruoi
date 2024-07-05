using NSubstitute.ReceivedExtensions;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.UI
{

    public class SupplyBoxClaimer : RewardClaimer
    {
        public bool isEpicBox;
        [SerializeField] BaseItem gem;
        [SerializeField] private SupplyBox supplyBox;

        protected override void Start()
        {
            base.Start();
            if (supplyBox == null)
            {
                supplyBox = GetComponentInParent<SupplyBox>();
            }
        }
        public override void PerformRewardAction()
        {
            SlotInventory slot = new SlotInventory();
            if (rewardsExtract != null && rewardsExtract.Count > 0)
            {
                ItemInventoryReward rw = rewardsExtract[0] as ItemInventoryReward;
                SlotInventory slotInventory = new SlotInventory()
                {
                    item = rw.item.ID,
                    category = rw.item.category.ID,
                    dataExtend = rw.extendData,
                    quantity = 1,
                    Empty = true,
                };
                slot = slotInventory;
            }
            if(isEpicBox)
            {
                HomeView.Instance.ShowSupplyBoxPanel(true, slot);
            }
            else
            {
                HomeView.Instance.ShowSupplyBoxPanel(false, slot);
            }    
        }

        public override void ShowVisualRequirement()
        {
            base.ShowVisualRequirement();

            IRequirement rq = GetActiveRequirement(requirement);

            if (rq is RewardAdsRequirement reward)
            {
                if(supplyBox == null)
                {
                    supplyBox = GetComponentInParent<SupplyBox>();
                }
                if (reward.IsMeetRequirement(null))
                {
                    supplyBox.cooldown = reward.GetTimeRemainAvailable();
                    supplyBox?.ShowAdsIcon(true);
                    Debug.Log("True");
                }
                else
                {
                    supplyBox?.ShowAdsIcon(false);
                    supplyBox.cooldown = reward.GetTimeRemainAvailable();
                    Debug.Log("False");
                }
            }
        }
        protected override void SetTextIcon()
        {
            IRequirement rq = GetActiveRequirement(requirement);
            if(rq is ItemInventoryRequirement item)
            {
                if (item.item.ID == gem.ID)
                {
                    itemText.text = $"x{item.amount}";
                }
                else
                {
                    int itemValue = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetQuantity(item.item);
                    itemText.text = $"{itemValue}/{item.amount}";
                }
            }    
        }
    }
}