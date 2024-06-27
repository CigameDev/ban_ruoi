using Sirenix.OdinInspector;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	[System.Serializable]
	public class Pack
	{
		public SimpleReward[] simpleRewards;
        [BoxGroup("RequirementOptions")]
        [SerializeReference]
        public RequirementOptions requirementOptions;
    }

    [System.Serializable]
    public class ListPack
    {
        public List<Pack> packs;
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