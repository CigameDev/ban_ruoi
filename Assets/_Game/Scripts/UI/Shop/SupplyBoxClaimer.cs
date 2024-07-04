using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{

    public class SupplyBoxClaimer : RewardClaimer
    {
        public bool isEpicBox;
        [SerializeField] BaseItem gem;
       
        public override void PerformRewardAction()
        {
            if(isEpicBox)
            {
                HomeView.Instance.ShowSupplyBoxPanel(true);
            }
            else
            {
                HomeView.Instance.ShowSupplyBoxPanel(false);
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