using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "GameSettingSO", menuName = "ScriptableObjects/GameSettingSO")]
    public class GameSettingSO : ScriptableObject
    {
        public bool isSkipSecondAbi;
        public bool isOpenAllMap;
        public bool disableRate;
        public bool isTestIap;

        public List<int> wavesWithMotherShip;

        public List<int> wavesWithMotherShipB;
    }

}