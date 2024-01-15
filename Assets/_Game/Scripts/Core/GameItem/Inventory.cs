using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{

	[System.Serializable]
	public class Inventory
	{
		public List<SlotInventory> slots = new List<SlotInventory>();
		
		public static System.Action<BehaviorInventoryEvent> onInventoryChangeEvent;
		public SlotInventory AddItem(BaseItem item, int quantity, IExtendData data = null)
        {
            SlotInventory slot;
            bool newSlot = false;
            var itemID = item.ID;
            var categoryItem = item.category;
            slot = slots.Find(x => x.item == itemID && x.category == categoryItem.ID && GetWeight(x) < 1);
            var oldQuantity = 0;
            int quantityCanAdd = 0;
            if (slot == null && quantity > 0)
            {
                quantityCanAdd = item.weightInventory == 0 ? quantity : (int)(1.0f / item.weightInventory);
                slot = new SlotInventory()
                {
                    item = itemID,
                    category = categoryItem.ID,
                    quantity = quantityCanAdd,
                    dataExtend = data ?? item.Data
                };
                slot.MainInventory = this;
                slots.Add(slot);
                newSlot = true;
            }
            else if (slot != null)
            {
                quantityCanAdd = quantity < 0 || item.weightInventory == 0
                    ? quantity
                    : (int)((1.0f - GetWeight(slot)) / item.weightInventory);
                oldQuantity = slot.quantity;
                slot.quantity += quantityCanAdd;
            }

            if (slot != null)
            {
                // auto use Item when add inventory
                if (
                    item && item.useIfExistInventory && item.useItemControllers != null &&
                    quantityCanAdd > 0 && !(item is IEquipAble))
                {
                    item.UseItem(Owner, slot: slot);
                    if (item.removeAfterUse)
                    {
                        slot.quantity -= quantityCanAdd;
                    }
                }

                if (newSlot && slot.quantity > 0)
                {
                    if (item && item is IEquipAble)
                    {
                        if (slot.dataExtend == null)
                        {
                            slot.dataExtend = item.Data;
                        }

                        if (slot.dataExtend is IEquipData equipData && equipData.IsEquip)
                        {
                            for (int i = 0; i < quantity; ++i)
                            {
                                Owner.EquipBehavior.EquipItem(slot);
                            }
                        }
                    }
                }

                if (slot.quantity <= 0)
                {
                    slots.Remove(slot);
                }

                if (oldQuantity != slot.quantity)
                {
                    onInventoryChangeEvent?.Invoke(new BehaviorInventoryEvent()
                    {
                        inventory = this,
                        previousQuantity = oldQuantity,
                        currentSlot = slot
                    });
                }
            }

            if (quantityCanAdd > 0 && quantity > quantityCanAdd)
            {
                AddItem(itemID, categoryItem, quantity - quantityCanAdd);
            }

            if (slot != null)
            {
                slot.MainInventory = this;
            }

            return slot;
        }
		
		
		public float GetWeight(SlotInventory slot)
		{
			var item = slot.GetItem();
			return item.weightInventory * slot.quantity;
		}
	}
	
	
	[System.Serializable]
	public class SlotInventory
	{
		[System.NonSerialized] private Inventory mainInventory;

		private BaseItem _baseItem; //cache item for performance
		public BaseItem GetItem()
		{
			if (_baseItem == null) //item id should not be changed direct
			{
				_baseItem = GameDatabase.Instance.GetItem<BaseItem>(item, category);
			}
			return _baseItem;
		}
		public T GetItem<T>() where T : BaseItem
		{
			var itemFound = GetItem();
			return itemFound is T baseItem ? baseItem : null;
		}
		#region Editor

#if UNITY_EDITOR
		private IEnumerable TreeStatView
		{
			get
			{
				var stats = new ValueDropdownList<string>();
				foreach (var stat in GameDatabase.Instance.categories)
				{
					stats.Add(new ValueDropdownItem<string>()
					{
						Text = stat.ID,
						Value = stat.ID
					});
				}

				return stats;
			}
		}
#endif

		#endregion

		public string item;

		[FormerlySerializedAs("cateGory")] [ValueDropdown("TreeStatView")]
		public string category;

		public int quantity;
		[SerializeReference] public IExtendData dataExtend;
		public bool Empty { get; set; }

		public Inventory MainInventory
		{
			get => mainInventory;
			set => mainInventory = value;
		}

		public int GetRank()
		{
			if (Empty) return -1;
			if (dataExtend != null) return dataExtend.Rank;
			return GetItem().rank;
		}
	}
	
	
	public interface IExtendData
	{
		int IndexSlot { get; set; }
		int Level { get; set; }
		int Rank { get; set; }
		bool IsEquip  { get; set; }
	}
	
	
	public struct BehaviorInventoryEvent
	{
		public Inventory inventory;
		public int previousQuantity;
		public SlotInventory currentSlot;
	}
	
	public interface IEquipAble
	{
	}

	[System.Serializable]
	public class ItemInstance : IExtendData
	{
		public int levelItem = 1;
		public int priceHistory;
		public int indexSlot = 0;
		public int rank = 0;
		public bool isEquip = false;
		public int Price
		{
			get => priceHistory;
			set => priceHistory = value;
		}

		public int IndexSlot
		{
			get => indexSlot;
			set => indexSlot = value;
		}

		public int Level
		{
			get => levelItem;
			set => levelItem = value;
		}

		public int Rank
		{
			get => rank;
			set => rank = value;
		}

		public bool IsEquip
		{
			get => isEquip;
			set => isEquip = value;
		}
	}
}