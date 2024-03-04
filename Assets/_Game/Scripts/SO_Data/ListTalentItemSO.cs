using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "ListTalentItemSO", menuName = "ScriptableObjects/ListTalentItemSO")]
    public class ListTalentItemSO : ScriptableObject
	{
		public List<TalentItemSO> listTalentItem;
	}
	
}