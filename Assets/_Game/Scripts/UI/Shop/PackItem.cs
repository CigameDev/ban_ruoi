using Facebook.Unity;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class PackItem : MonoBehaviour
	{
        [SerializeField]protected TextMeshProUGUI packName;
        [SerializeField] protected TextMeshProUGUI amountReward;
        [SerializeField]protected bool isMultiRequirement;
        [SerializeField] protected RewardClaimer rewardClaimer_1,rewardClaimer_2;
        public IRequirement requirement;
        private Pack pack;
        private IReward reward;

        private void Start()
        {

        }

        private void OnDestroy()
        {
           
        }
        public void SetPack(Pack pack)
        {
            if(pack == null) return;
            packName.text = pack.packName;
            this.pack = pack;
            this.reward = pack.rewards;
            if(reward is ItemInventoryReward _reward)
            {
                amountReward.text = _reward.GetText();
            }    
            requirement = this.pack.requirement;
            SetRewardClaimer();
        }    

        private void SetRewardClaimer()
        {

            rewardClaimer_1.SetReward(reward);

            if (!isMultiRequirement)
            {
                if (rewardClaimer_2)
                {
                    rewardClaimer_2.gameObject.SetActive(false);
                }
                rewardClaimer_1.SetRequirement(requirement);
            }
            else
            {
                rewardClaimer_2.SetReward(reward);
                if (rewardClaimer_2)
                {
                    rewardClaimer_2.gameObject.SetActive(true);
                }
                List<IRequirement> listRq = new List<IRequirement>();
                if (requirement is RequirementOptions option)
                {
                    listRq = option.GetAllRequirements();
                    if (listRq.Count >= 2)
                    {
                        rewardClaimer_1.SetRequirement(listRq[0]);
                        rewardClaimer_2.SetRequirement(listRq[1]);
                    }
                    else
                    {
                        Debug.Log("Setup bi sai ,can 2 phan tu requirement");
                    }
                }
                else if (requirement is AlterRequirement alter)
                {
                    rewardClaimer_1.SetRequirement(alter.mainRequirement);
                    rewardClaimer_2.SetRequirement(alter.alterRequirement);
                }
                else
                {
                    Debug.LogError("Requirement phai la dang Requirement option hoac alter Requirement");
                }
            }
        }
    }
	
}