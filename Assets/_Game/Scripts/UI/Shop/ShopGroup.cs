using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{

	public class ShopGroup : BaseItem<ShopGroupData>
	{
		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{

		}

        public override void setData(ShopGroupData data)
        {
            base.setData(data);

			//show ui by data
        }


    }

	[System.Serializable]
	public class ShopGroupData
	{
		public List<ChapterPackConfig> chapterPackConfigs;
	}

	[System.Serializable]
	public class ChapterPackConfig
	{
		public int gold;
		public int gem;
		public int epicKeyCard;
		public int randomMode;
		public float priceReal;
		public float priceSale;
		
	}
}