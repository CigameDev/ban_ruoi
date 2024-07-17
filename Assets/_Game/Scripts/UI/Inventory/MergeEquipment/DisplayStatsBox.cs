using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class DisplayStatsBox : BaseBox<DisplayStatItem, StatItemData>
	{
		public void setData(List<StatItemData> data)
		{
			DataSource = data;
		}
	}
	
}