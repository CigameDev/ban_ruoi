using System.Collections.Generic;
using System.Linq;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
    [CreateAssetMenu(fileName = "CombineCacheData", menuName = "ScriptableObjects/CombineCacheData")]
    public class CombineCacheData : SerializedScriptableObject
    {
        public Dictionary<string, int> itemAndRarity;
        public Dictionary<string, int> slotAndRarity;
        public EquipmentRecipeConfigVariable equipmentRecipeConfigVariable;
        public Dictionary<string, int> blueprints;
        
        public RecipeMerge GetRecipeMerge(SlotInventory slotInventory)
        {
            return equipmentRecipeConfigVariable.Value.FindRecipeMatch(slotInventory);
        }

        [Button]
        public void BuildCache()
        {
            itemAndRarity = new Dictionary<string, int>();
            slotAndRarity = new Dictionary<string, int>();
            blueprints = new Dictionary<string, int>();
            var data = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<CharacterEquipmentItem>();
            foreach (var d in data)
            {
                var info = d.dataExtend as ItemInstance;

                var keyItemRarity = BuildKeySameType(d);
                itemAndRarity.TryAdd(keyItemRarity, 0);

                itemAndRarity[keyItemRarity] += 1;

                var keySlotRarity = BuildKeySameSlot(d);
                slotAndRarity.TryAdd(keySlotRarity, 0);

                slotAndRarity[keySlotRarity] += 1;
            }

            var dataBlueprint =
                GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<EquipmentBlueprintItem>();
            foreach (var b in dataBlueprint)
            {
                var key = BuildKeySameSlotBlueprint(b);
                blueprints.TryAdd(key, 0);
                blueprints[key] += b.quantity;
            }
        }

        private string BuildKeySameType(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            return slotInventory.GetItem().ID + "_" +
                   (rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID);
        }

        private string BuildKeySameSlot(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            return slotInventory.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID +
                   (rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID);
        }

        private string BuildKeySameSlotBlueprint(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            return slotInventory.GetItem<EquipmentBlueprintItem>().characterEquipmentSlot.ID +
                   slotInventory.GetItem<EquipmentBlueprintItem>().rarity.ID;
        }

        private Dictionary<string, int> _dictCheckType;
        private Dictionary<string, int> _dictCheckSlot;

        public bool IsCanMerge(SlotInventory slotCheck)
        {
            var result = CheckCanMerge(slotCheck);
            // Debug.Log($"Check Can Merge {result} {slotCheck.GetItem().ID}");
            return result;
        }

        private bool CheckCanMerge(SlotInventory slotCheck)
        {
            var itemId = slotCheck.item;
            var recipe = equipmentRecipeConfigVariable.Value.FindRecipeMatch(slotCheck);
            if (recipe == null) return false;
            _dictCheckType = new Dictionary<string, int>();
            _dictCheckSlot = new Dictionary<string, int>();
            _dictCheckType.Add(BuildKeySameType(slotCheck), 1);
            _dictCheckSlot.Add(BuildKeySameSlot(slotCheck), 1);
            foreach (var matReq in recipe.mergeRequirements)
            {
                if (matReq.requireSameType)
                {
                    var keyType = BuildKeySameType(slotCheck, matReq.itemRarity);
                    _dictCheckType.TryAdd(keyType, 0);
                    _dictCheckType[keyType] += 1;
                }

                if (matReq.requireSameSlot)
                {
                    var keySlot = BuildKeySameSlot(slotCheck, matReq.itemRarity);
                    _dictCheckSlot.TryAdd(keySlot, 0);
                    _dictCheckSlot[keySlot] += 1;
                    if (matReq.allowBlueprint)
                    {
                        if (blueprints.TryGetValue(keySlot, out var exists))
                        {
                            _dictCheckSlot[keySlot] -= exists;
                        }
                    }
                }
            }

            foreach (var checkType in _dictCheckType)
            {
                if (itemAndRarity.TryGetValue(checkType.Key, out var exists))
                {
                    if (exists < checkType.Value) return false;
                }
                else
                {
                    return false;
                }
            }

            foreach (var checkSlot in _dictCheckSlot)
            {
                if (slotAndRarity.TryGetValue(checkSlot.Key, out var exists))
                {
                    if (exists < checkSlot.Value) return false;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        public RecipeController GetRecipeCtrl(SlotInventory slotItemData)
        {
            return RecipeController.BuildRecipeController(slotItemData, equipmentRecipeConfigVariable.Value);
        }

        public List<SlotInventory> GetBlueprintInfo()
        {
            return GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<EquipmentBlueprintItem>().ToList();
        }

        public SlotInventory GetBlueprintMatch(RecipeController recipeController)
        {
            return GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<EquipmentBlueprintItem>()
                .FirstOrDefault(recipeController.IsMaterialMerge);
        }
    }
}