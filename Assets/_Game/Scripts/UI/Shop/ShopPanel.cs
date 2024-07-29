using System;
using EazyEngine.UI;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class ShopPanel : BaseBox<ShopGroup, ShopGroupData>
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