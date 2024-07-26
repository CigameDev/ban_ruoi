using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "CheatSO", menuName = "ScriptableObjects/CheatSO")]
    public class CheatSO : ScriptableObject
	{
        public bool isSkipSecondAbi;
        public bool isOpenAllMap;
        public bool disableRate;
        public bool isTestIap;
    }
	
}