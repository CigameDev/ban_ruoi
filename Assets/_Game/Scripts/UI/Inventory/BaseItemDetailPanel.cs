using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	public class BaseItemDetailPanel : ItemDetailBasePanel
	{
		[PropertyOrder(3)] public ImageSpritePicker[] rankFrames;
		[PropertyOrder(1)] public TMP_Text levelText;
		public Button btnUse;
		public MMF_Player onUsePlayer;
      
		public override void SetData(SlotInventory slot)
		{
			base.SetData(slot);
			// levelText.text = $"Lv.{slot.dataExtend.Level}";
			//Todo Inv: rank
			// foreach (var frame in rankFrames)
			// {
			// 	frame.setFrameIndex(Mathf.Max(BaseItem.rank, slot.dataExtend.Rank));
			// }

			//Todo Inv: use exists
			// if (btnUse)
			// 	btnUse.gameObject.SetActive(!BaseItem.useIfExistInventory);
		}

		public void UseItem()
		{
			container.close();
			//Todo Inv: use exists
			// MainSlot.MainInventory.UseItem(MainSlot);
			if (MainSlot.quantity == 0)
			{
				container.close();
			}

			onUsePlayer?.PlayFeedbacks();
		}
	}
}