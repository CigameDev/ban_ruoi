using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
      fileName = "LevelRewardReadDatabase.asset",
      menuName = "Database Load Data Handler/LevelRewardReadDatabase",
      order = 120)]
    public class LevelRewardReadDatabase : MonoBehaviour
	{
        public Dictionary<string, BaseItem> baseItemConfig;

    }

}