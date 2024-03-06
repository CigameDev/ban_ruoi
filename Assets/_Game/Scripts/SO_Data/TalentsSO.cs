using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "TalentsSO", menuName = "ScriptableObjects/TalentsSO")]
    public class TalentsSO : ScriptableObject
	{
		public List<TalentItem> talents;
	}
	
}