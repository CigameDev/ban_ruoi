using EazyEngine.UI;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{

	public class ShopGroup : BaseItem<ShopGroupData>
	{
        // Start is called before the first frame update
        private void OnEnable()
        {
            
        }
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
			Debug.Log("Show");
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
		public int id;
		public string title;
		public List<PackInfos> packInfos;
	}


    [System.Serializable]
    public enum TicketType
	{
		Free,
		Ads,
		Gold,
		Gem,
		Money
	}

    [System.Serializable]
    public enum Reward
	{
		Gold,
		Gem,
		EpicKeyCard,
		RandomMode
	}

    [System.Serializable]
	public class RewardDetail
	{
		public Reward reward;
		public int amount;
	}
    [System.Serializable]
	public class PackInfos
	{
		public TicketType ticketType;
		//public List<RewardDetail> rewardDetails;
		public List<SimpleReward> rewards;
		public string packName;
		public string packDes;
		public float priceReal;
		public float priceSale;
		public float discount;//giam gia (0,1)

        public float GetDiscountedPrice()
        {
            return (priceSale * (1 - discount));
        }
    }
}