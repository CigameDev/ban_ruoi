using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        public Dictionary<int, int> itemAndRarity;
        public Dictionary<int, int> slotAndRarity;
        public EquipmentRecipeConfigVariable equipmentRecipeConfigVariable;
        public Dictionary<int, int> blueprints;
        public GameEvent eventDataReady;
        private static StringBuilder _stringBuilder;

        private Dictionary<SlotInventory, bool> _mergeCheckMap;

        private Dictionary<SlotInventory, bool> MergeCheckMap
        {
            get
            {
                if (_mergeCheckMap == null)
                {
                    _mergeCheckMap = new Dictionary<SlotInventory, bool>();
                }

                return _mergeCheckMap;
            }
        }


        public RecipeMerge GetRecipeMerge(SlotInventory slotInventory)
        {
            return equipmentRecipeConfigVariable.Value.FindRecipeMatch(slotInventory);
        }

        private void OnEnable()
        {
            eventDataReady.AddListener(OnDataReady);
        }

        private void OnDataReady()
        {
            Inventory.onInventoryChangeEvent -= OnInventoryChange;
            Inventory.onInventoryChangeEvent += OnInventoryChange;
            BuildCache();
        }

        private void OnInventoryChange(BehaviorInventoryEvent obj)
        {
            if (obj.inventory == GameDatabase.Instance.playerDataVariable.Value.inventory)
            {
                var item = obj.currentSlot.GetItem();
                if (item is CharacterEquipmentItem)
                {
                    if (obj.behaviorType == BehaviorType.DataChanged)
                    {
                        ProcessForCacheNewData(obj.currentSlot, obj);
                        _mergeCheckMap = null;
                    }
                    else
                    {
                        ProcessForCache(obj.currentSlot, obj.currentSlot.quantity - obj.previousQuantity);
                        _mergeCheckMap = null;
                    }
                }
                else if (item is EquipmentBlueprintItem)
                {
                    ProcessForCacheBlueprint(obj.currentSlot, obj.currentSlot.quantity - obj.previousQuantity);
                    _mergeCheckMap = null;
                }
            }
        }

        private void OnDisable()
        {
            Inventory.onInventoryChangeEvent -= OnInventoryChange;
            eventDataReady.RemoveListener(OnDataReady);
        }

        [Button]
        public void BuildCache()
        {
            _stringBuilder = new StringBuilder();
            itemAndRarity = new Dictionary<int, int>();
            slotAndRarity = new Dictionary<int, int>();
            blueprints = new Dictionary<int, int>();
            var data = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<CharacterEquipmentItem>();
            foreach (var d in data)
            {
                ProcessForCache(d);
            }

            var dataBlueprint =
                GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<EquipmentBlueprintItem>();
            foreach (var b in dataBlueprint)
            {
                ProcessForCacheBlueprint(b, b.quantity);
            }
        }


        private void ProcessForCacheNewData(SlotInventory d, BehaviorInventoryEvent behaviorInventoryEvent)
        {
            // Debug.Log("Detect Change Data");
            var info = d.dataExtend as ItemInstance;
            var oldInfo = behaviorInventoryEvent.oldData as ItemInstance;

            //remove old rarity quantity
            var keyItemRarity = BuildKeySameType(d, oldInfo.ItemRarity);
            itemAndRarity.TryAdd(keyItemRarity, 0);
            d.MergeKeyType = keyItemRarity;

            itemAndRarity[keyItemRarity] -= d.quantity;
            // Debug.Log($"Detect Change Data {keyItemRarity} {qty} => {itemAndRarity[keyItemRarity]}");


            //add new rarity quantity
            keyItemRarity = BuildKeySameType(d, info.ItemRarity);
            itemAndRarity.TryAdd(keyItemRarity, 0);
            d.MergeKeyType = keyItemRarity;

            itemAndRarity[keyItemRarity] += d.quantity;
            // Debug.Log($"Detect Change Data {keyItemRarity} {qty} => {itemAndRarity[keyItemRarity]}");


            //remove old rarity quantity
            keyItemRarity = BuildKeySameSlot(d, oldInfo.ItemRarity);
            slotAndRarity.TryAdd(keyItemRarity, 0);
            d.MergeKeySlot = keyItemRarity;

            slotAndRarity[keyItemRarity] -= d.quantity;
            // Debug.Log($"Detect Change Data {keyItemRarity} {qty} => {itemAndRarity[keyItemRarity]}");


            //add new rarity quantity
            keyItemRarity = BuildKeySameSlot(d, info.ItemRarity);
            slotAndRarity.TryAdd(keyItemRarity, 0);
            d.MergeKeySlot = keyItemRarity;

            slotAndRarity[keyItemRarity] += d.quantity;
            // Debug.Log($"Detect Change Data {keyItemRarity} {qty} => {itemAndRarity[keyItemRarity]}");
        }

        private void ProcessForCache(SlotInventory d, int quantity = 1)
        {
            var info = d.dataExtend as ItemInstance;

            var keyItemRarity = BuildKeySameType(d);
            itemAndRarity.TryAdd(keyItemRarity, 0);
            d.MergeKeyType = keyItemRarity;

            itemAndRarity[keyItemRarity] += quantity;

            var keySlotRarity = BuildKeySameSlot(d);
            slotAndRarity.TryAdd(keySlotRarity, 0);
            d.MergeKeySlot = keySlotRarity;

            slotAndRarity[keySlotRarity] += quantity;
        }

        private void ProcessForCacheBlueprint(SlotInventory b, int quantity = 1)
        {
            var key = BuildKeySameSlotBlueprint(b);
            blueprints.TryAdd(key, 0);
            blueprints[key] += quantity;
            b.MergeKeySlot = key;
        }

        public static int BuildKeySameType(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            _stringBuilder.Clear();
            _stringBuilder.Append(slotInventory.GetItem().ID);
            _stringBuilder.Append((rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID));
            return _stringBuilder.ToString().GetHashCode();
            /*return (slotInventory.GetItem().ID + "_" +
                   (rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID)).GetHashCode();*/
        }

        public static int BuildKeySameSlot(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            _stringBuilder.Clear();
            _stringBuilder.Append(slotInventory.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID);
            _stringBuilder.Append((rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID));
            return _stringBuilder.ToString().GetHashCode();
            // return (slotInventory.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID +
            //        (rarity?.ID ?? (slotInventory.dataExtend as ItemInstance).ItemRarity.ID)).GetHashCode();
        }

        private int BuildKeySameSlotBlueprint(SlotInventory slotInventory, ItemRarity rarity = null)
        {
            _stringBuilder.Clear();
            _stringBuilder.Append(slotInventory.GetItem<EquipmentBlueprintItem>().characterEquipmentSlot.ID);
            _stringBuilder.Append(slotInventory.GetItem<EquipmentBlueprintItem>().rarity.ID);
            return _stringBuilder.ToString().GetHashCode();
            // return (slotInventory.GetItem<EquipmentBlueprintItem>().characterEquipmentSlot.ID +
            //        slotInventory.GetItem<EquipmentBlueprintItem>().rarity.ID).GetHashCode();
        }

        private Dictionary<int, int> _dictCheckType;
        private Dictionary<int, int> _dictCheckSlot;

        public bool IsCanMerge(SlotInventory slotCheck)
        {
            if (MergeCheckMap.TryGetValue(slotCheck, out var state))
            {
                return state;
            }

            var result = CheckCanMerge(slotCheck);
            MergeCheckMap.Add(slotCheck, result);
            return result;
        }

        private bool CheckCanMerge(SlotInventory slotCheck)
        {
            var itemId = slotCheck.item;
            
            var recipe = equipmentRecipeConfigVariable.Value.FindRecipeMatch(slotCheck);
            if (recipe == null) return false;
            _dictCheckType = new Dictionary<int, int>();
            _dictCheckSlot = new Dictionary<int, int>();
            // _dictCheckType.Add(BuildKeySameType(slotCheck), 1);
            // _dictCheckSlot.Add(BuildKeySameSlot(slotCheck), 1);
            _dictCheckType.Add(slotCheck.MergeKeyType, 1);
            _dictCheckSlot.Add(slotCheck.MergeKeySlot, 1);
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
            var find = GameDatabase.Instance.playerDataVariable.Value.Inventory.GetItems<EquipmentBlueprintItem>();
            return find?.FirstOrDefault(recipeController.IsMaterialMerge);
        }
    }
}