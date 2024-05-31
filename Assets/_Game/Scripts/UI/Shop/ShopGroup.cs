using EazyEngine.UI;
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
    public enum RewardType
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
		public RewardType rewardType;
		public List<RewardDetail> rewardDetails;
		public string description;
		public float costReal;
		public float costSale;
		public float discount;//giam gia (0,1)

        public float GetDiscountedCost()
        {
            return (costSale * (1 - discount));
        }
    }
}