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
			var item = mainSlot.GetItem() as CharacterEquipmentItem;
			var itemInfo = mainSlot.dataExtend as ItemInstance;
			if (item == null || itemInfo == null) return null;
			var recipeMatch = recipes.FirstOrDefault(x => x.mainMergeRarity == itemInfo.ItemRarity);
			if (recipeMatch == null) return null;
			return recipeMatch;
		}
	}

	[Serializable]
	public class RecipeController
	{
		private SlotInventory _mainSlot;
		private RecipeMerge _recipeMerge;
		private SlotInventory[] _materials;
		private RecipeController(RecipeMerge recipeMerge,SlotInventory slotInventory)
		{
			_recipeMerge = recipeMerge;
			_mainSlot = slotInventory;
			_materials = new SlotInventory[_recipeMerge.mergeRequirements.Count];
		}


		public static RecipeController BuildRecipeController(SlotInventory mainSlot,EquipmentRecipeConfig availableRecipe)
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
			return false;
		}
	}


	[Serializable]
	public class RecipeMerge
	{
		public string Label => (resultRarity?.name ?? "Undefined") + " = " +  (mainMergeRarity?.name ?? "Undefined")
		                       + " + " +  string.Join(" + ",mergeRequirements.Select(x=> x.itemRarity.name  + x.GetOption()))
		;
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
		[ShowIf("@!requireSameType")]
		public bool requireSameSlot;


		public string GetOption()
		{
			return $"[{Convert.ToInt16(allowBlueprint)}{Convert.ToInt16(requireSameType)}{Convert.ToInt16(requireSameSlot)}]";
		}
	}
}