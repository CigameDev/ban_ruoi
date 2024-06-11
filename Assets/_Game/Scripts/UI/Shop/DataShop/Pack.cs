using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	[System.Serializable]
	public class Pack : MonoBehaviour
	{
        public string packName;
		public SimpleReward[] simpleRewards;
        public float priceReal;
        public float priceSale;
        public PackType packType;
        public ClaimMethod[] claimMethods;

        public ClaimMethod GetClaimMethod()
        {
            foreach (ClaimMethod claimMethod in claimMethods)
            {
                if(claimMethod.CanPurchase())return claimMethod;
            }
            return null;
        }    
    }
    public enum PackType
    {
        Chapterpack,
        DailyShop,
        DrawEvent,
        SupplyBox,
        Gold,
        Gem,
    }

    [System.Serializable]
    public class ClaimMethod
    {
        public ClaimType claimType;
        public int requiredAds;
        public int requiredGems;
        public int requiredNormalKeys;
        public int requiredEpicKeys;

        public int maxPurchases;//so lan co the mua gioi han(-1 nghia la khong gioi han)
        private int currentPurchases;// so lan da mua

        public bool CanPurchase()
        {
            if (maxPurchases == -1) return true;
            return currentPurchases < maxPurchases;
        }

        public void Purchase()
        {
            if(CanPurchase())
            {
                currentPurchases++;
            }    
        }
    }

    public enum ClaimType
    {
        Free,
        Ads,
        Gold,
        Gem,
        NormalKey,
        Epickey,
        Money
    }

}