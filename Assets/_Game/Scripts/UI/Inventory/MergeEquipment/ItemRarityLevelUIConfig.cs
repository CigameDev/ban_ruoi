using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
    [System.Serializable]
    public class ItemRarityLevelUIConfig
    {
        public List<ItemRarityLevelConfig> rarityLevelConfigs;

        public ItemRarityLevelConfig FindConfigRarityLevel(ItemRarity rarity)
        {
            // var rarityStateConfig = rarityLevelConfigs.Where(x => x.itemRarity.level <= rarity.level)
            //     .OrderBy(x => x.baseLevel).Last();
            // return rarityStateConfig;
            return rarityLevelConfigs.LastOrDefault(x => x.itemRarity.level <= rarity.level);
        }
    }
}