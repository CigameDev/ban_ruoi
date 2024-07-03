using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Equipment
{
    [System.Serializable]
    public class ItemRarityLevelUIConfig
    {
        public List<ItemRarityLevelConfig> rarityLevelConfigs;

        public ItemRarityLevelConfig FindConfigRarityLevel(ItemRarity rarity)
        {
            var rarityStateConfig = rarityLevelConfigs.Where(x => x.itemRarity.level <= rarity.level)
                .OrderBy(x => x.baseLevel).Last();
            return rarityStateConfig;
        }
    }
}