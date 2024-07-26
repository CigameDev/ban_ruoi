using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
    public class PackItem_SupplyBox : PackItem
    {
        [SerializeField] protected RewardClaimer rewardClaimer_2;
        protected override void SetRewardClaimer()
        {
            rewardClaimer_1.SetReward(reward);
            rewardClaimer_2.SetReward(reward);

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