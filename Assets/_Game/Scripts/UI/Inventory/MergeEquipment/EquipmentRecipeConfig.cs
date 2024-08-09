using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;

namespace SpaceShip.UI
{
    [Serializable]
    public class EquipmentRecipeConfig
    {
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "@Label")]
        public List<RecipeMerge> recipes;

        public RecipeMerge FindRecipeMatch(SlotInventory mainSlot)
        {
            if (mainSlot.RecipeMerge != null && IsCorrectRecipe(mainSlot,mainSlot.RecipeMerge)) return mainSlot.RecipeMerge;
            var item = mainSlot.GetItem() as CharacterEquipmentItem;
            var itemInfo = mainSlot.dataExtend as ItemInstance;
            if (item == null || itemInfo == null) return null;
            var recipeMatch = recipes.FirstOrDefault(x => x.mainMergeRarity == itemInfo.ItemRarity);
            if (recipeMatch == null) return null;

            mainSlot.RecipeMerge = recipeMatch;
            return recipeMatch;
        }

        private bool IsCorrectRecipe(SlotInventory mainSlot, RecipeMerge mainSlotRecipeMerge)
        {
            return mainSlotRecipeMerge.mainMergeRarity == (mainSlot.dataExtend as ItemInstance)?.ItemRarity;
        }
    }

    [Serializable]
    public class RecipeController
    {
        private SlotInventory _mainSlot;
        private RecipeMerge _recipeMerge;
        private SlotInventory[] _materials;

        public int TotalMaterial => _materials.Length;

        private RecipeController(RecipeMerge recipeMerge, SlotInventory slotInventory)
        {
            _recipeMerge = recipeMerge;
            _mainSlot = slotInventory;
            _materials = new SlotInventory[_recipeMerge.mergeRequirements.Count];
        }


        public static RecipeController BuildRecipeController(SlotInventory mainSlot,
            EquipmentRecipeConfig availableRecipe)
        {
            // var item = mainSlot.GetItem() as CharacterEquipmentItem;
            // var itemInfo = mainSlot.dataExtend as ItemInstance;
            // if (item == null || itemInfo == null) return null;
            // var recipeMatch = availableRecipe.recipes.FirstOrDefault(x => x.mainMergeRarity == itemInfo.ItemRarity);
            // if (recipeMatch == null) return null;
            var recipeMatch = availableRecipe.FindRecipeMatch(mainSlot);
            if (recipeMatch == null) return null;
            return new RecipeController(recipeMatch, mainSlot);
        }

        public bool TryFillRequirement(SlotInventory slotInventory)
        {
            return FillRequirement(slotInventory, true) > -1;
        }


        public int FillRequirement(SlotInventory slotItemData, bool isTry = false)
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                if (_materials[i] == null &&
                    _recipeMerge.mergeRequirements[i].IsMeetRequirement(_mainSlot, slotItemData))
                {
                    if (!isTry)
                    {
                        _materials[i] = slotItemData;
                    }

                    return i;
                }
            }

            return -1;
        }

        public bool IsMaterialMerge(SlotInventory slotCheck)
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                if (_materials[i] == null && _recipeMerge.mergeRequirements[i].IsMeetRequirement(_mainSlot, slotCheck))
                {
                    return true;
                }
            }

            return false;
        }

        public SlotInventory GetPreviewData()
        {
            var item = _mainSlot.GetItem() as CharacterEquipmentItem;
            var itemInfo = _mainSlot.dataExtend as ItemInstance;
            if (item == null || itemInfo == null) return null;
            var itemInstance = new ItemInstance()
            {
                rarity = _recipeMerge.resultRarity.ID,
                Level = itemInfo.Level
            };
            return new SlotInventory()
            {
                category = _mainSlot.category,
                dataExtend = itemInstance,
                Empty = false,
                item = item.ID,
                Preview = true
            };
        }

        public SlotInventory GetPreviewMaterial(int indexMaterial)
        {
            if (indexMaterial >= TotalMaterial) return null;
            var material = _recipeMerge.mergeRequirements[indexMaterial];
            return material.GetPreviewData(_mainSlot);
        }

        public bool IsReadyMerge()
        {
            return _materials.All(x => x != null);
        }

        public void UnFillRequirement(SlotInventory slotData)
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                if (_materials[i] == slotData)
                {
                    _materials[i] = null;
                    return;
                }
            }
        }

        public bool IsCanUseMerge(SlotInventory slotItemData)
        {
            return IsMaterialMerge(slotItemData) &&
                   (slotItemData.GetItem() is not EquipmentBlueprintItem || slotItemData.quantity > 0);
        }

        public int GetIndexMaterial(SlotInventory matFind)
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                if (_materials[i] == matFind) return i;
            }

            return -1;
        }
    }


    [Serializable]
    public class RecipeMerge
    {
        public string Label => (resultRarity?.name ?? "Undefined") + " = " + (mainMergeRarity?.name ?? "Undefined")
                               + " + " + string.Join(" + ",
                                   mergeRequirements.Select(x => x.itemRarity.name + x.GetOption()));

        public ItemRarity resultRarity;
        public ItemRarity mainMergeRarity;
        public List<MergeMaterialRequire> mergeRequirements;
    }

    [Serializable]
    public class MergeMaterialRequire
    {
        public ItemRarity itemRarity;
        public bool allowBlueprint;
        public bool requireSameType;
        [ShowIf("@!requireSameType")] public bool requireSameSlot;


        public string GetOption()
        {
            return
                $"[{Convert.ToInt16(allowBlueprint)}{Convert.ToInt16(requireSameType)}{Convert.ToInt16(requireSameSlot)}]";
        }

        public bool IsMeetRequirement(SlotInventory slotMain, SlotInventory slotCheck)
        {
            if (slotCheck == null || slotMain == null) return false;

            if (slotCheck.GetItem() is EquipmentBlueprintItem blueprintItem)
            {
                if (allowBlueprint)
                {
                    if (blueprintItem.characterEquipmentSlot.ID ==
                        slotMain.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID
                        && blueprintItem.rarity.ID == itemRarity.ID
                       )
                    {
                        return true;
                    }

                    return false;
                }

                return false;
            }

            if (requireSameType)
            {
                if (slotMain.GetItem().ID != slotCheck.GetItem().ID) return false;
            }

            if (requireSameSlot)
            {
                if (slotMain.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID !=
                    slotCheck.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID) return false;
            }

            if (slotCheck.dataExtend is ItemInstance itemInstance)
            {
                if (itemInstance.ItemRarity.ID != itemRarity.ID) return false;
            }
            else return false;

            return true;
        }

        public SlotInventory GetPreviewData(SlotInventory slotMain)
        {
            if (allowBlueprint || requireSameSlot)
            {
                var blueprint = GameDatabase.Instance
                    .GetItems<EquipmentBlueprintItem>(GameDatabase.Instance.blueprintCategory.ID).FirstOrDefault(x =>
                        x.characterEquipmentSlot == slotMain.GetItem<CharacterEquipmentItem>().characterEquipmentSlot
                        && x.rarity.ID == itemRarity.ID
                        );
                if (blueprint == null) return null;
                return new SlotInventory()
                {
                    category = blueprint.category.ID,
                    dataExtend = null,
                    Empty = true,
                    item = blueprint.ID,
                    Preview = true
                };
            }
            else
            {
                return new SlotInventory()
                {
                    category = slotMain.category,
                    dataExtend = new ItemInstance()
                    {
                        rarity = itemRarity.ID
                    },
                    Empty = true,
                    item = slotMain.GetItem().ID,
                    Preview = true
                };
            }
        }
    }
}