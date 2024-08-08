using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
    [CreateAssetMenu(fileName = "EquipmentDownGradeConfigData",
        menuName = "ScriptableObjects/EquipmentDownGradeConfigData")]
    public class EquipmentDownGradeConfigData : SerializedScriptableObject
    {
        public HashSet<EquipmentBlueprintItem> listItems = new();

        [Button]
        private void GetItems()
        {
            var items = GameDatabase.Instance.GetItems<EquipmentBlueprintItem>().ToList();
            listItems.AddRange(items);
        }

        public ItemAndQuantity GetDesiredBlueprintItem(SlotInventory item)
        {
            if (item.dataExtend is not ItemInstance itemInfo ||
                item.GetItem() is not CharacterEquipmentItem characterItem)
            {
                return null;
            }

            var rarity = itemInfo.ItemRarity;
            var slot = characterItem.characterEquipmentSlot;

            var matchingItem = listItems.FirstOrDefault(entry => 
                entry.rarity.itemRarityTier.level == rarity.itemRarityTier.level && entry.characterEquipmentSlot == slot);

            var amount = 2 * (rarity.level - rarity.itemRarityTier.level) - 1;
            
            if (matchingItem != null)
            {
                return new ItemAndQuantity
                {
                    item = matchingItem,
                    amount = amount
                };
            }

            return null;
        }

    }
}