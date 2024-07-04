using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class RequirementObject : MonoBehaviour
	{
		public IRequirement requirement;
        public IReward reward;
        public ShopGroupType type { get; set; }
        [SerializeField] Image iconItem;
        [SerializeField] TextMeshProUGUI itemText;
        [SerializeField] TextMeshProUGUI actionText;

		private Button btnRequire;

        private void Start()
        {
            btnRequire = GetComponent<Button>();
			btnRequire.onClick.AddListener(OnClickButton);
        }

        private void OnClickButton()
        {
            if (requirement == null) return;

            Debug.Log("Click Requirement" + "   " + requirement.GetTextCost());
            if (requirement.IsMeetRequirement(null))
            {
                Debug.Log("Claim");
                //claim
                if(reward != null)
                {
                    reward.Claim();
                }
                bool result = requirement.FillRequirement(null, ShowVisualAfterPurchase, null);
                //if (type == ShopGroupType.SupplyBox)
                {
                    HomeView.Instance.ShowSupplyBoxPanel(true);
                }
            }
        }

        public void SetRequirement(IRequirement rq)
        {
            this.requirement = rq;
            ShowVisualRequirement();
        }
        public void SetReward(IReward rw)
        {
            this.reward = rw;
        }    
        public void ShowVisualRequirement()
        {
            actionText.text = requirement.GetTextCost();
            if(requirement is ItemInventoryRequirement inven)
            {
                actionText.gameObject.SetActive(false);
                iconItem.gameObject.SetActive(true);
                SetIconIem(inven.GetIconRequirement());
                itemText.gameObject.SetActive(true);
                SetTextIcon(inven.GetTextCost());
            }
            else if(requirement is IRequireSwitch requireSwitch)
            {
                if(requireSwitch.GetActiveRequirement() is ItemInventoryRequirement inven2)
                {
                    actionText.gameObject.SetActive(false);
                    iconItem.gameObject.SetActive(true);
                    SetIconIem(inven2.GetIconRequirement());
                    itemText.gameObject.SetActive(true);
                    SetTextIcon(inven2.GetTextCost());

                }
                else
                {
                    actionText.gameObject.SetActive(true);
                    iconItem.gameObject.SetActive(false);
                    itemText.gameObject.SetActive(false);
                }
            } 
            else if(requirement is RewardAdsRequirement)
            {
                actionText.gameObject.SetActive(false);
                iconItem.gameObject.SetActive(false);
                itemText.gameObject.SetActive(false);
            }    
            else
            {
                actionText.gameObject.SetActive(true);
                iconItem.gameObject.SetActive(false);
                itemText.gameObject.SetActive(false);
            }    
                
        }
        private void ShowVisualAfterPurchase(bool value)
        {
            ShowVisualRequirement();
        }    
        private void SetIconIem(Sprite sprite)
        {
            if(iconItem != null && sprite != null)
            {
                iconItem.sprite = sprite;
            }    
        }    

        private void SetTextAction(string textAction)
        {
            if(actionText != null)
            {
                actionText.text = textAction;
            }    
        }    
        private void SetTextIcon(string textIcon)
        {
            if(textIcon != null)
            {
                itemText.text = textIcon;
            }    
        }    

        private void OnDestroy()
        {
            btnRequire.onClick.RemoveListener(OnClickButton);
        }
    }
	
}