using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.UI
{
    [CreateAssetMenu(fileName = "EquipmentDownGradeConfigData",
        menuName = "ScriptableObjects/EquipmentDownGradeConfigData")]
    public class EquipmentDownGradeConfigData : SerializedScriptableObject
    {
        public List<EquipmentBlueprintItem> listItems = new();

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
                entry.rarity == rarity && entry.characterEquipmentSlot == slot);

            if (matchingItem != null)
            {
                return new ItemAndQuantity
                {
                    item = matchingItem,
                    //TODO: Change this by formula
                    amount = 1
                };
            }

            return null;
        }

    }
}