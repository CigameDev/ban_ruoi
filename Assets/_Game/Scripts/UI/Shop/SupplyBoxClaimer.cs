using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{

    public class SupplyBoxClaimer : RewardClaimer
    {
        public bool isEpicBox;
        [SerializeField] BaseItem gem;

        private ItemRarityTier itemRarityTier;
        private ItemInstance itemInstance;
        public override void PerformRewardAction()
        {
            if(rewardsExtract != null && rewardsExtract.Count > 0)
            {
                if (rewardsExtract[0] is ItemInventoryReward itemInven)
                {
                    itemInstance = itemInven.extendData as ItemInstance;
                }
            }
            if(isEpicBox)
            {
                HomeView.Instance.ShowSupplyBoxPanel(true, itemInstance);
            }
            else
            {
                HomeView.Instance.ShowSupplyBoxPanel(false, itemInstance);
            }    
        }

        public override void ShowVisualRequirement()
        {
            base.ShowVisualRequirement();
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