using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
	public class DisplayBoosterBox : BaseBox<ItemDisplayBoosterUI,BoosterInfo>
	{

		public void ShowData(List<BoosterConfig> configs, SlotInventory mainSlot)
		{
			var boosters = new List<BoosterInfo>();
			for(int i = 0 ; i < configs.Count ; ++i)
			{
				var config = configs[i];
				boosters.Add(new BoosterInfo()
				{
					config = config,
					level = mainSlot.dataExtend.Level,
					rank =mainSlot.GetRank()
				});
			}

			DataSource = boosters;
		}
		// Start is called before the first frame update
		void Start()
		{
        
		}

		// Update is called once per frame
		void Update()
		{
        
		}
	}
}