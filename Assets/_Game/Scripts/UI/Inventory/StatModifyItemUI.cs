using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class StatModifyInfo
	{
		public StatType stat;
		public float changeValue;
	}
	
	public class StatModifyItemUI : BaseItem<StatModifyInfo>
	{
		public TMP_Text valueChange;
		public Image iconStat;
		public Color positive ,negative ;
		public override void setData(StatModifyInfo data)
		{
			base.setData(data);
			// var percentText = data.stat.percent ? "%" : "";
			/*var changeValueSign = data.changeValue > 0 ? "+" : "";
			var color = data.changeValue > 0 ? positive : negative;
			var des =
				$"{changeValueSign}{data.changeValue} {GetStatName(data.stat.ID)}";
			valueChange.text = des;
			valueChange.color = color;
			iconStat.sprite = data.stat.Icon;*/
		}

		private string GetStatName(string statId)
		{
			return string.Empty;
			// var stats = StatCollection.Instance.GetStat(statId);
			// return stats != null ? stats.Name : string.Empty;
		}

	}
	
}