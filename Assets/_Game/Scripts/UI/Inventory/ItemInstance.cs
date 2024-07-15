using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	public interface ISellItem
	{
		int Price { get; set; }
	}

	/*public interface IExtendData
	{
		int IndexSlot { get; set; }
		int Level { get; set; }
		int Rank { get; set; }
		bool IsEquip  { get; set; }
	}*/
	public interface IEquipData
	{
		bool IsEquip { get; set; }
	}

	/*
	[System.Serializable]
	public class ItemInstance : IExtendData, ISellItem, IEquipData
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
	}*/
}