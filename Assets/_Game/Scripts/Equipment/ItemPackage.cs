using Sirenix.OdinInspector;
using SpaceShip.Core;
using System;
using System.Collections.Generic;
using System.Linq;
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

    [Serializable]
    public class ItemRandomConfig : RandomConfig<BaseItem>
    {
    }

    [Serializable]
    public class ItemTierRandomConfig : RandomConfig<ItemTier>
    {
    }

    [Serializable]
    public class RarityTierRandomConfig : RandomConfig<ItemRarityTier>
    {
    }

    [Serializable]
    public class RarityRandomConfig : RandomConfig<ItemRarity>
    {
    }

    [System.Serializable]
    public abstract class ItemExtractConfig : RandomConfig<BaseItem>
    {
        public abstract ItemTreasureInfo ExtractData();
    }

    [System.Serializable]
    public class ItemRarityExtract : ItemExtractConfig
    {
        public ItemRarity itemRarity;
        public CharacterEquipmentSlot itemSlot;
        public ItemTier itemTier;
        public override ItemTreasureInfo ExtractData()
        {
            return ExtractCharacterEquip();
        }


        private ItemTreasureInfo ExtractCharacterEquip()
        {
            var allData = GameDatabase.Instance.GetItems<CharacterEquipmentItem>();

            var filteredData = allData.Where(x =>
         (itemTier == null || x.equipmentSet.itemTier == itemTier) &&
         (itemSlot == null || x.characterEquipmentSlot == itemSlot)).ToList();
         

            if(filteredData.Count ==0)
            {
                return null;
            }
            var selectedItem = filteredData[Random.Range(0, filteredData.Count)];

            var itemTreasureInfo = new ItemTreasureInfo()
            { 
                item = selectedItem,
                quantity =1,
                rarityID = itemRarity?.ID
            };


            return itemTreasureInfo;
        }
    }

    [System.Serializable]
    public class CategoryExtractConfig : ItemExtractConfig
    {
        public CategoryItem categoryItem;
        public ItemTierRandomConfig[] itemTier;
        public RarityTierRandomConfig[] rarityTier;
        [SerializeReference]
        public IControlExtract[] iControlExtract;
        public override ItemTreasureInfo ExtractData()
        {
            ItemTreasureInfo result = ExtractCharacterEquip();
            if (iControlExtract != null && iControlExtract.Length > 0)
            {
                foreach (var icontrol in iControlExtract)
                {
                    result = icontrol.ExtractData(this, result);
                }
            }
            return result;
        }

        private ItemTreasureInfo ExtractCharacterEquip()
        {
            var itemTierSelected = (itemTier == null || itemTier.Length == 0) ? null : itemTier.RandomWithWeight();
            ItemRarityTier rarityTierSelected = null;
            if (rarityTier == null || rarityTier.Length == 0)
            {
                var allRarityTier = GameDatabase.Instance.GetItems<ItemRarityTier>();
                allRarityTier.Shuffle();
                rarityTierSelected = allRarityTier.FirstOrDefault();
            }
            else
            {
                rarityTierSelected = rarityTier.RandomWithWeight().value;
            }

            var allItem = GameDatabase.Instance.GetItems<CharacterEquipmentItem>(categoryItem.ID);
            var poolItem = allItem.Where(x =>
                (itemTierSelected == null || x.equipmentSet.itemTier == itemTierSelected.value)
            ).ToList();
            var itemSelect = new ItemTreasureInfo()
            {
                item = poolItem[Random.Range(0, poolItem.Count())],
                quantity = 1,
                rarityID = GameDatabase.Instance.GetItems<ItemRarity>().Where(x => x.itemRarityTier == rarityTierSelected).OrderBy(x => x.level).FirstOrDefault()?.ID
            };

            return itemSelect;
        }
    }

    [System.Serializable]
    public class ItemMinMaxExtractConfig : ItemExtractConfig
    {
        public int min;
        public int max;

        public override ItemTreasureInfo ExtractData()
        {
            var result = new ItemTreasureInfo()
            {
                item = value
            };
            result.quantity = Random.Range(min, max);
            return result;
        }
    }


    /*[System.Serializable]
    public class ItemAndRankExtractConfig : ItemExtractConfig
    {
        public int quantity = 1;
        public IntRandomConfig[] quantityConfig;
        public string rarity;
        public IntRandomConfig[] rankConfig;

        public override ItemTreasureInfo ExtractData()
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
    }*/


    [CreateAssetMenu(menuName = "Game Item SO/ItemPackage", fileName = "ItemPackage.asset")]
    public class ItemPackage : BaseItem 
    {
        [NonSerialized]
        public static IPackageExtract alterExtract; //use intercept extract
        [SerializeReference] public ItemExtractConfig[] items;
        public ItemTreasureInfo[] Extract()
        {
            if (alterExtract != null) return alterExtract.Extract();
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
            Debug.Log(results[0].item.name +"nameeeeeeeeeeeeeeeeeee");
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

#if UNITY_EDITOR
        [Button]
        private void TestExtract(int time)
        {
            for (int i = 0; i < time; i++)
            {
                Debug.Log($"Extract Time {time}");
                var tryExtract = Extract();
                for (int j = 0; j < tryExtract.Length; j++)
                {
                    Debug.Log($"{JsonUtility.ToJson(tryExtract[j])}");
                }
            }
        }
#endif

        //Assign Item
        /*public BaseItem[] itemPool;
        public List<Vector2Int> rate;

        [Button]
        public void Assign()
        {
            var list = new List<ItemExtractConfig>();
            for (int i = 0; i < itemPool.Length; ++i)
            {
                list.Add(new ItemExtractConfig()
                {
                    value = itemPool[i],
                    weight = rate.Find(x => x.x == itemPool[i].rank).y
                });
            }

            list.RemoveAll(x => x.weight == 0);
            items = list.ToArray();
        }*/
    }

    public interface IPackageExtract
    {
        ItemTreasureInfo[] Extract();
    }
    public interface IControlExtract
    {
        ItemTreasureInfo Modify(ItemTreasureInfo result,
            CategoryExtractConfig characterEquipmentExtractConfig);

        ItemTreasureInfo ExtractData(CategoryExtractConfig characterEquipmentExtractConfig,
            ItemTreasureInfo itemTreasureInfo);
    }

    [System.Serializable]
    public class ItemTreasureInfo
    {
        public BaseItem item;
        public int quantity;
        public string rarityID;
    }


    [Serializable]
    public class EquipmentTreasureInfo : ItemTreasureInfo
    {
        public ItemRarity rarity;

        public ItemRarity Rarity
        {
            get
            {
                if (rarity == null && !string.IsNullOrWhiteSpace(rarityID))
                {
                    rarity = GameDatabase.Instance.GetItem<ItemRarity>(rarityID);
                }

                return rarity;
            }
        }
    }


    [System.Serializable]
    public class ModifyRankEquipmentItemNumberTime : IControlExtract
    {
        public string saveKey;
        public int time = 1;
        public ItemRarity rarityAlter;

        private int current = -1;

        public int Current
        {
            get
            {
                if (current == -1)
                {
                    current = GameDatabase.Instance.LoadData(saveKey, 0);
                    if (current < 0) current = 0;
                }

                return current;
            }
            set { current = value; }
        }


        public ItemTreasureInfo Modify(ItemTreasureInfo result,
            CategoryExtractConfig characterEquipmentExtractConfig)
        {
            return null;
        }

        public ItemTreasureInfo ExtractData(CategoryExtractConfig characterEquipmentExtractConfig,
            ItemTreasureInfo itemTreasureInfo)
        {
            Current++;
            if (Current == time)
            {
                itemTreasureInfo.rarityID = rarityAlter.ID;
            }

            if (itemTreasureInfo.rarityID == rarityAlter.ID)
            {
                Current = 0;
            }

            GameDatabase.Instance.SaveData(saveKey, Current);

            return itemTreasureInfo;
        }
    }

    [System.Serializable]
    public class AddControlExtractSO : IControlExtract
    {
        public ControlExtractSO controlExtractSo;
        public ItemTreasureInfo Modify(ItemTreasureInfo result, CategoryExtractConfig characterEquipmentExtractConfig)
        {
            return controlExtractSo.Modify(result, characterEquipmentExtractConfig);
        }

        public ItemTreasureInfo ExtractData(CategoryExtractConfig characterEquipmentExtractConfig, ItemTreasureInfo itemTreasureInfo)
        {
            return controlExtractSo.ExtractData(characterEquipmentExtractConfig, itemTreasureInfo);
        }
    }
    
    
    public interface IModifyGachaRate
    {
        List<ItemWidthWeight> ModifyRate(List<ItemWidthWeight> originRate);
    }
    
    
    [System.Serializable]
    public class ItemWidthWeight
    {
        public CharacterEquipmentSlot categorySlot;
        public float weight;
    }
}