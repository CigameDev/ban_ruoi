using Sirenix.OdinInspector;
using SpaceShip.Core;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
    fileName = "BaseItemNameConfig.asset",
    menuName = "Database Load Data Handler/BaseItemNameConfig",
    order = 120)]
    public class BaseItemNameConfig : SerializedScriptableObject
	{
        public Dictionary<string, BaseItem> baseItemConfig;

        public BaseItem GetItemFromName(string name)
        {
            BaseItem baseItem = baseItemConfig.FirstOrDefault(x =>x.Key == name).Value;
            return baseItem;
        }    

    }

}