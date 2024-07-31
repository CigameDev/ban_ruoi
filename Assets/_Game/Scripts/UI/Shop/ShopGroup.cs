using EazyEngine.UI;
using I2.Loc;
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

        [SerializeField] protected TextMeshProUGUI titleGroup;
        [SerializeField] protected bool IsDynamic;
        

        private ShopGroupData shopGroupData;

        protected virtual void Start()
        {
            LocalizationManager.OnLocalizeEvent += UpdateTextI2;
        }


        public override void setData(ShopGroupData data)
        {
            base.setData(data);
            UpdateTextI2();
            if(!IsDynamic)
            {
                List<PackItem> packItems = GetComponentsInChildren<PackItem>().ToList();
                for (int i = 0; i < packItems.Count; i++)
                {
                    if (Data.packs.Count > i)
                    {
                        packItems[i].SetPack(Data.packs[i]);
                    }
                }
            }    
            //List<PackItem> packItems = GetComponentsInChildren<PackItem>().ToList();
            //for (int i = 0; i < packItems.Count; i++)
            //{
            //    if (Data.packs.Count > i)
            //    {
            //        packItems[i].SetPack(Data.packs[i]);
            //    }
            //}

            InitializePackItems(data);
        }

        protected virtual void InitializePackItems(ShopGroupData data)
        {
            // Logic để khởi tạo các phần tử gói
        }

        protected void UpdateTextI2()
        {
            string title = LocalizationManager.GetTranslation(GameConst.SHOP + Data.idShopGroupData);
            if(titleGroup)
            {
                titleGroup.text = !string.IsNullOrEmpty(title) ? title : Data.title;
            }

        }

        protected  virtual void OnDestroy()
        {
            LocalizationManager.OnLocalizeEvent -= UpdateTextI2;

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
        public List<Pack> packs;
    }
}