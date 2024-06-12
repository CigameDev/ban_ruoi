using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "TalentsSO", menuName = "ScriptableObjects/TalentsSO")]
    public class TalentsSO : ScriptableObject
	{
		public List<Talent> allTalents;
	}


	[System.Serializable]
	public class Talent
	{
		public int id;
		public bool isSpecial;
		public int amount;
		public int costGold;
		public int costPoint;
        public TalentItem talentItem;
	}
	
}