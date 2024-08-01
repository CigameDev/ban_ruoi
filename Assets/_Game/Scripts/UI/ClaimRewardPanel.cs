using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class ClaimRewardPanel : BaseBox<RewardItemUI,RewardData>
	{
		public PopupInfoRewardsGameEvent popupInfoRewardsGameEvent;
		public UIElement content;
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
			GameDatabase.instance.playerDataVariable.Raise();
		}
		private List<IReward> _rewards;
		private void OnCommandShowRewards(PopupInfoRewards obj)
		{
			_rewards = new List<IReward>();
			ExtractRewards(_rewards, obj.rewards);
			List<RewardData> rewardDatas = new List<RewardData>();
			foreach (var r in _rewards)
			{
				rewardDatas.Add(new RewardData(){reward = r});
			}

			DataSource = rewardDatas;
			content.show();
			ClaimRewards();
		}
		
		public List<IReward> ExtractRewards(List<IReward> rewardList, List<IReward> rewards)
		{
			foreach (var reward in rewards)
			{
				var rewardClone = reward.Clone();
				switch (rewardClone)
				{
					case MultiReward multi:
						var extract = multi.ExtractRewards();
						foreach (var extractInfo in extract)
						{
							ExtractRewards(rewardList, extractInfo);
						}

						break;
					default:
						rewardList.Add(rewardClone);
						break;
				}
			}

			return rewardList;
		}
		
		public List<IReward> ExtractRewards(List<IReward> rewardList, IReward reward)
		{
			switch (reward)
			{
				case MultiReward multi:
					var extract = multi.ExtractRewards();
					foreach (var extractInfo in extract)
					{
						ExtractRewards(rewardList, extractInfo);
					}

					break;
				default:
					rewardList.Add(reward);
					break;
			}

			return rewardList;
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