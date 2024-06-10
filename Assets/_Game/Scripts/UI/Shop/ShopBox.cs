using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class ShopBox : BaseBox<ShopGroup,ShopGroupData>
	{
        public void SetData(List<ShopGroupData> datas)
        {
            DataSource = datas;
        }

        public void ClaimReward(object item)
        {
            var i = (ShopGroup)item;
            var index = i.Index;
        }
    }
   


}