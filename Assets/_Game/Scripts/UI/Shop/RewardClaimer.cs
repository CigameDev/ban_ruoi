using BansheeGz.BGDatabase;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class RewardClaimer : MonoBehaviour
    {
        public IRequirement requirement;
        public IReward reward;

        protected List<IReward> rewardsExtract;

        [SerializeField] protected Button btnRequire;
        [SerializeField] protected Image iconItem;
        [SerializeField] protected TextMeshProUGUI itemText;
        [SerializeField] protected TextMeshProUGUI actionText;

        protected  virtual void Start()
        {
            btnRequire.onClick.AddListener(OnClickButtonRequire);
        }

        protected void OnClickButtonRequire()
        {
            Debug.Log("Click Requirement");
            if(requirement == null)
            {
                Debug.Log("Requirement Null ");
                return;
            }    
            if (requirement.IsMeetRequirement(null))
            {
                ClaimReward();
            }
            else
            {
                Debug.Log("khong du tai nguyen");
            }
        }
        public void ClaimReward()
        {
            if(reward is PackageReward packageReward)
            {
                rewardsExtract = packageReward.ExtractRewards();
            }
            requirement.FillRequirement(null, VisualAfterPurchase, null);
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

        public virtual void ShowVisualRequirement()
        {
            SetTextAction();
            SetTextIcon();
            SetIconIem();

            VisualByRequirement();
        }
        public virtual void PerformRewardAction()
        {

        }
        public void VisualAfterPurchase(bool value)
        {
            ShowVisualRequirement();
            reward.Claim();
            PerformRewardAction();
        }

        protected virtual void SetIconIem()
        {
            if (iconItem != null)
            {
                Sprite sp = requirement.GetIcon();
                if (sp != null)
                {
                    iconItem.sprite = sp;
                }
            }
        }

        protected virtual void SetTextAction()
        {
            if (actionText != null)
            {
                actionText.text = requirement.GetTextCost();
            }
        }
        protected virtual void SetTextIcon()
        {
            if (itemText != null)
            {
                itemText.text = requirement.GetTextCost();
            }
        }

        protected virtual void VisualByRequirement()
        {
            IRequirement rq = GetActiveRequirement(this.requirement);
            if(rq is FreeRequirement)
            {
                iconItem?.gameObject.SetActive(false);
                itemText?.gameObject.SetActive(false);
                actionText?.gameObject.SetActive(true);
            }
            else if(rq is RewardAdsRequirement)
            {
                iconItem?.gameObject.SetActive(false);
                itemText?.gameObject.SetActive(false);
                actionText?.gameObject.SetActive(false);
            }   
            else if(rq is ItemInventoryRequirement)
            {
                iconItem?.gameObject.SetActive(true);
                itemText?.gameObject.SetActive(true);
                actionText?.gameObject.SetActive(false);
            }
        }

        protected IRequirement GetActiveRequirement(IRequirement _requirement)
        {
            if(_requirement is FreeRequirement || _requirement is RewardAdsRequirement || _requirement is ItemInventoryRequirement)return _requirement;

            if(_requirement is AlterRequirement alter)
            {
                return GetActiveRequirement(alter.GetActiveRequirement());
            }    
            else if(_requirement is RequirementOptions options)
            {
                return GetActiveRequirement(options.GetActiveRequirement());
            }
            return null;
        }    
        protected void OnDestroy()
        {
            btnRequire.onClick.RemoveListener(OnClickButtonRequire);
        }
    }

}