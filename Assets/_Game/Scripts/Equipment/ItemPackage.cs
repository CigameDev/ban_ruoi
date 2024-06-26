using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Equipment
{
	public static partial class RPGUltis
    {
        public static T1 RandomWithWeight<T1>(this T1[] array) where T1 : RandomWeightConfig
        {
            var totalWeight = 0.0f;
            foreach (var element in array)
            {
                totalWeight += element.weight;
            }

            var newArray = new List<T1>(array);
            newArray.Shuffle();
            var rand = Random.Range(0, totalWeight);
            totalWeight = 0;
            foreach (var element in newArray)
            {
                totalWeight += element.weight;
                if (totalWeight > rand)
                {
                    return element;
                }
            }

            return null;
        }
    }

    public abstract class RandomWeightConfig
    {
        public int weight = 1;
    }

    public abstract class RandomConfig<T> : RandomWeightConfig
    {
        public T value;
    }

    [System.Serializable]
    public class IntRandomConfig : RandomConfig<int>
    {
    }

    [System.Serializable]
    public class ItemExtractConfig : RandomConfig<BaseItem>
    {
        public int quantity = 1;
        public IntRandomConfig[] quantityConfig;
        public int rank = 0;
        public IntRandomConfig[] rankConfig;

        public virtual ItemTreasureInfo ExtractData()
        {
            var result = new ItemTreasureInfo
            {
                item = value
            };
            if (quantityConfig.Length > 0 || rankConfig.Length > 0 )
            {
                if (quantityConfig.Length > 0)
                {
                    var quantityResult = quantityConfig.RandomWithWeight();
                    if (quantityResult != null)
                    {
                        result.quantity = quantityResult.value;
                    }
                }
                else
                {
                    result.quantity = quantity;
                }

                if (rankConfig.Length > 0)
                {
                    var rankResult = rankConfig.RandomWithWeight();
                    if (rankResult != null)
                    {
                        result.rank = rankResult.value;
                    }
                }
                else
                {
                    result.rank = rank;
                }
            }
            else
            {
                result.quantity = quantity;
                result.rank = rank;
            }

            return result;
        }
    }
    
	[CreateAssetMenu(menuName = "Game Item SO/ItemPackage",fileName = "ItemPackage.asset")]
	public class ItemPackage : BaseItem
	{
		[SerializeReference] public ItemExtractConfig[] items;

		public ItemTreasureInfo[] Extract()
		{
			List<ItemTreasureInfo> results = new List<ItemTreasureInfo>();
			foreach (var item in items.Where(x => x.weight == 0))
			{
				results.Add(item.ExtractData());
			}

			var result = items.Where(x => x.weight > 0).ToArray().RandomWithWeight();
			if (result != null)
			{
				results.Add(result.ExtractData());
				// return new ItemTreasureInfo[] { result.ExtractData() };
			}

			return results.ToArray();
			// return Array.Empty<ItemTreasureInfo>();
		}

		public ItemTreasureInfo[] ExtractWithRank(int rank)
		{
			var result = items.RandomWithWeight();
			if (result != null)
				return new ItemTreasureInfo[] { result.ExtractData() };
			return Array.Empty<ItemTreasureInfo>();
		}

		//Assign Item
		public BaseItem[] itemTool;
		public List<Vector2Int> rate;

		[Button]
		public void Assign()
		{
			var list = new List<ItemExtractConfig>();
			for (int i = 0; i < itemTool.Length; ++i)
			{
				list.Add(new ItemExtractConfig()
				{
					value = itemTool[i],
					weight = rate.Find(x => x.x == itemTool[i].rank).y
				});
			}

			list.RemoveAll(x => x.weight == 0);
			items = list.ToArray();
		}
	}
	
	public interface IControlExtract
	{
	}

	[System.Serializable]
	public class ItemTreasureInfo
	{
		public BaseItem item;
		public int quantity;
		public int rank;
	}
}