using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class IdleRewardItem : BaseItem<IdleRewardData>
	{
		public Image icon;
		public Image bgImg;
		public TMP_Text quantity;
		public override void setData(IdleRewardData data)
		{
			base.setData(data);
			icon.sprite = data.reward.GetIcon();
			if (data.reward is ItemInventoryReward itemInventoryReward)
			{
				bgImg.sprite = itemInventoryReward.item.GetIcon("BG_1");
			}else if (data.reward is PackageReward packageReward)
			{
				bgImg.sprite = packageReward.item.GetIcon("BG_1");
			}

			quantity.text = data.reward.GetText();
		}
	}


	[System.Serializable]
	public class IdleRewardData
	{
		public IRewardCanModify reward;
	}
}