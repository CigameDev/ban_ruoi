using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{

    public class ShopGroup : BaseItem<ShopGroupData>
    {

        [SerializeField] private TextMeshProUGUI titleGroup;

        private ShopGroupData shopGroupData;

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
            titleGroup.text = Data.title;
            List<PackItem> packItems = GetComponentsInChildren<PackItem>().ToList();
            for (int i = 0; i < packItems.Count; i++)
            {
                if (Data.packs.Count > i)
                {
                    packItems[i].SetPack(Data.packs[i]);
                }
            }
        }
    }

    [System.Serializable]
    public class ShopData
    {
        public List<ShopGroupData> shopDatas;
    }

    [System.Serializable]
    public class ShopGroupData
    {
        public string idShopGroupData;
        public int id;
        public string title;
        public ShopGroupType type;
        public List<Pack> packs;
    }

    public enum ShopGroupType
    {
        ChapterPack,
        DailyShop,
        DrawEvent,
        SupplyBox,
        Gem,
        Gold
    }
}