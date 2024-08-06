using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class ClaimRewardPanel : BaseBox<RewardItemUI,RewardData>
	{
		public PopupInfoRewardsGameEvent popupInfoRewardsGameEvent;
		public UIElement content;
		public GameEvent eventHideIAPBlocking;

        private void OnEnable()
		{
			popupInfoRewardsGameEvent.AddListener(OnCommandShowRewards);
        }

		private void OnDisable()
		{
			popupInfoRewardsGameEvent.RemoveListener(OnCommandShowRewards);
		}

		public void ClaimRewards()
		{
			foreach (var r in _rewards)
			{
				r.Claim();
			}
			GameDatabase.Instance.playerDataVariable.Raise();
		}
		private List<IReward> _rewards;
		private void OnCommandShowRewards(PopupInfoRewards obj)
		{
			_rewards = new List<IReward>();
			LogicUtils.ExtractRewards(_rewards, obj.rewards);
			List<RewardData> rewardDatas = new List<RewardData>();
			foreach (var r in _rewards)
			{
				rewardDatas.Add(new RewardData(){reward = r});
			}

			DataSource = rewardDatas;
			content.show();
			if (obj.saveType == RewardClaimTiming.Immediate)
			{
				ClaimRewards();
				Debug.Log("Nhan reward");
			}

            eventHideIAPBlocking?.Raise();
        }


    }
	
	[System.Serializable]
	public class PopupInfoRewards
	{
		public bool IsCanMulti => canMulti && saveType != RewardClaimTiming.Immediate;
		public bool canMulti = true;
		public RewardClaimTiming saveType = RewardClaimTiming.OnClaim;
		[SerializeReference]
		public List<IReward> rewards;
		public string location;
	}
	
	
	public enum RewardClaimTiming
	{
		Immediate,
		OnClaim
	}
}