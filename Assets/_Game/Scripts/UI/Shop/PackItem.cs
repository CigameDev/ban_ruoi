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
        [SerializeField] protected RewardClaimer rewardClaimer_1;
        public IRequirement requirement;
        private Pack pack;
        protected IReward reward;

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

        protected virtual void SetRewardClaimer()
        {
            rewardClaimer_1.SetReward(reward);
            rewardClaimer_1.SetRequirement(requirement);
        }
    }
	
}