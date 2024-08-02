using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class CharacterEquipmentUpgradeCostConfigEvent : UnityEvent<CharacterEquipmentUpgradeCostConfig>
    {
    }

    [CreateAssetMenu(
        fileName = "CharacterEquipmentUpgradeCostConfigVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "CharacterEquipmentUpgradeCostConfig",
        order = 120)]
    public class CharacterEquipmentUpgradeCostConfigVariable : BaseVariable<CharacterEquipmentUpgradeCostConfig,
        CharacterEquipmentUpgradeCostConfigEvent>
    {
        public List<ItemAndQuantity> GetListPrice(CharacterEquipmentItem equipmentItem, int level)
        {
            var upgradeConfig = Value.lstCost.Last(x => x.level <= level);
            List<ItemAndQuantity> lst = new List<ItemAndQuantity>();
            lst.Add(new ItemAndQuantity()
                { item = GameDatabase.Instance.goldItem, amount = upgradeConfig.goldRequired });
            lst.Add(new ItemAndQuantity()
                { item = equipmentItem.characterEquipmentSlot.upgradeMaterial, amount = upgradeConfig.chipsetRequired });
            return lst;
        }

        public int GetMaxLevelCanUpgrade(CharacterEquipmentItem characterEquipmentItem, int currentLevel, int maxLevel)
        {
            var currentCost = GetListPrice(characterEquipmentItem,currentLevel);
            int goldBalance = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetQuantity(currentCost[0].item);
            int chipsetBalance = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetQuantity(currentCost[1].item);
            
            
            var lstCostItem = Value.lstCost.Where(x => x.level >= currentLevel).ToList();

            int costGold = currentCost[0].amount;
            int costChipset = currentCost[1].amount;
            
            

            int levelUpgrade = currentLevel;
            int costLevel = 0;
            bool isFailed = false;
            for (int i = currentLevel; i <= maxLevel; i++)
            {
                if (lstCostItem.Count > costLevel)
                {
                    costGold = lstCostItem[costLevel].goldRequired;
                    costChipset = lstCostItem[costLevel].chipsetRequired;
                    costLevel++;
                }
                goldBalance -= costGold;
                chipsetBalance -= costChipset;
                levelUpgrade++;
                if (goldBalance < 0 || chipsetBalance < 0 || levelUpgrade >= maxLevel)
                {
                    isFailed = true;
                    break;
                }
            }

            return (isFailed ? (levelUpgrade - 1) : levelUpgrade);
        }

        [Button]
        public List<ItemAndQuantity> GetListPriceFromAndToLevel(CharacterEquipmentItem characterEquipmentItem, int from, int to)
        {
            from = Mathf.Max(1, from); //cap from always from 1
            var upgradeConfig = Value.lstCost.Where(x => x.level >= from && x.level < to).ToList();
            if (upgradeConfig.Count == 0) return null;
            int costGold = upgradeConfig[0].goldRequired;
            int costChipset = upgradeConfig[0].chipsetRequired;

            if (upgradeConfig[0].level > from)
            {
                var indexCost = Value.lstCost.IndexOf(upgradeConfig[0]);
                costGold = Value.lstCost[indexCost - 1].goldRequired;
                costChipset = Value.lstCost[indexCost - 1].chipsetRequired; 
            }

            int totalGold = 0;
            int totalChip = 0;
            int currentIndexConfig = 0;
            for (int i = from; i < to; i++)
            {
                if (upgradeConfig[currentIndexConfig].level <= i)
                {
                    costGold = Value.lstCost[currentIndexConfig].goldRequired;
                    costChipset = Value.lstCost[currentIndexConfig].chipsetRequired; 
                    currentIndexConfig++;
                    if (currentIndexConfig >= upgradeConfig.Count)
                    {
                        totalGold += (costGold * (to - i));
                        totalChip += (costChipset * (to - i));
                        break;
                    }
                }
                totalGold += costGold;
                totalChip += costChipset;
            }

            
            
            List<ItemAndQuantity> lst = new List<ItemAndQuantity>();
            lst.Add(new ItemAndQuantity()
                { item = GameDatabase.Instance.goldItem, amount = totalGold });
            lst.Add(new ItemAndQuantity()
                { item = characterEquipmentItem.characterEquipmentSlot.upgradeMaterial, amount = totalChip });
            return lst;
        }
    }
}