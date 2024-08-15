using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using SpaceShip.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ZUnityIAP;
using static BansheeGz.BGDatabase.BGJsonRepoModel;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
     fileName = "ShopDataReadDatabase.asset",
     menuName = "Database Load Data Handler/ShopDataReadDatabase",
     order = 120)]
    public class ShopDataReadDatabase : SerializedScriptableObject,IDatabaseLoad
    {
        private const string FreeRequirement = "Free";
        private const string AdsRequirement = "Ads";
        private const string IAPRequirement = "IAP";
        private const string NonConsumable = "NonConsumable";
        private const string Consumable = "Consumable";
        public Dictionary<string, BaseItem> baseItemConfig;
        private List<IRequirement> requirements = new List<IRequirement>();

        public ShopDataVariable shopDataVariable;
        public ListIAPItemVariable iapConfig;

#if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            #region IAP LOAD
            iapConfig.Value.items.Clear();
            iapConfig.nonConsumable.Clear();
            iapConfig.consumable.Clear();
            var iapItems = new List<IAPItem>();
            var dbShop = Bgdb_SHOP.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach (var slot in dbShop)
            {
                if (string.IsNullOrEmpty(slot.Bgdb_productId)) continue;

                IAPItem iapItem = new IAPItem();
                iapItem.IdProduct = slot.Bgdb_productId;
                iapItem.rewards = slot.Bgdb_Rewards;
                iapItem.price = slot.Bgdb_Price;
                iapItem.discount = slot.Bgdb_Discount;
                iapItem.packID = slot.Bgdb_IDPack;
                iapItem.isFirstTimeDouble = slot.Bgdb_FirstTimeDouble;
                iapItem.typeIAP = slot.Bgdb_IapType;

                if (iapItem.typeIAP == NonConsumable)
                {
                    iapConfig.nonConsumable.Add(iapItem.IdProduct);
                }
                else if (iapItem.typeIAP == Consumable)
                {
                    iapConfig.consumable.Add(iapItem.IdProduct);
                }
                iapItems.Add(iapItem);

            }

            iapConfig.Value.items = iapItems.ToList();
            EditorUtility.SetDirty(iapConfig);
            AssetDatabase.SaveAssetIfDirty(iapConfig);
            #endregion

            #region REWARDS_REQUIREMENT_LOAD
            requirements.Clear();
            var entities = Bgdb_SHOP.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach (var item in entities)
            {
                ShopGroupData shopGroupData = shopDataVariable.Value.shopDatas.FirstOrDefault(x => x.idShopGroupData == item.Bgdb_IdShopGroupData);
                if (shopGroupData != null)
                {
                    Pack pack = shopGroupData.packs.FirstOrDefault(p => p.idPack == item.Bgdb_IDPack);
                    if (pack == null)
                    {
                        pack = new Pack();
                        pack.idPack = item.Bgdb_IDPack;
                        shopGroupData.packs.Add(pack);
                    }
                    pack.packName = item.Bgdb_PackName;

                    string requirementDataString = item.Bgdb_Requirements;
                    string productId = item.Bgdb_productId;
                    if (!string.IsNullOrEmpty(requirementDataString))
                    {
                        if (pack.requirement != null)
                        {
                            string[] requirementPairs = requirementDataString.Split('|');
                            if (requirementPairs.Length == 1)
                            {
                                UpdateSingleRequirement(requirementPairs[0],productId, pack.requirement);
                            }
                            else if (pack.requirement is RequirementOptions requirementOptions)
                            {
                                UpdateRequirementOptions(requirementPairs, requirementOptions);
                            }

                            requirements.Add(pack.requirement);
                        }
                        else
                        {
                            Debug.LogError(pack.packName + "Chua setup ,vao ShopDataVariable Setup ");
                        }
                    }

                    string rewardDataString = item.Bgdb_Rewards;
                    if (!string.IsNullOrEmpty(rewardDataString))
                    {
                        pack.rewards = PareReward(rewardDataString);
                    }
                }
            }
            #endregion
        }
#endif

        private IReward PareReward(string rewardDataString)
        {
            string[] rewardPairs = rewardDataString.Split('|');
            if (rewardPairs.Length == 1)
            {
                return CreateReward(rewardPairs[0]);
            }
            else if (rewardPairs.Length > 0)
            {
                ListReward listReward = new ListReward();
                listReward.rewards = rewardPairs.Select(rp => CreateReward(rp)).Where(reward => reward != null).ToList();
                return listReward;
            }
            return null;
        }

        private IReward CreateReward(string rewardPair)
        {
            string[] rewardData = rewardPair.Split(';');
            string name = rewardData[0];
            BaseItem baseItem = baseItemConfig.FirstOrDefault(x => x.Key == name).Value;
            if (baseItem != null)
            {
                if (baseItem is ItemPackage itemPackage)
                {
                    PackageReward packageReward = new PackageReward { item = itemPackage, amount = int.Parse(rewardData[1]) };
                    packageReward.extractByAmount = true;
                    return packageReward;
                    //return new PackageReward { item = itemPackage, amount = int.Parse(rewardData[1]) };
                }
                else
                {
                    return new ItemInventoryReward { item = baseItem, amount = int.Parse(rewardData[1]) };
                }
            }
            return null;
        }

        private void UpdateSingleRequirement(string requirementData, string productId,IRequirement requirement)
        {
            if (requirement == null) return;

            string[] rqData = requirementData.Split(';');
            string requirementType = rqData[0];
            int requirementValue = 0;
            if (rqData.Length > 1)
            {
                int tempValue;
                if (int.TryParse(rqData[1],out tempValue))
                {
                    requirementValue = tempValue;
                }
            }

            switch (requirementType)
            {
                case FreeRequirement:
                    if (requirement is FreeRequirement freeRequirement)
                    {
                        SetNumberTimeAvailable(freeRequirement.availableControl, requirementValue);
                    }
                    break;
                case AdsRequirement:
                    if (requirement is RewardAdsRequirement rewardAdsRequirement)
                    {
                        SetNumberTimeAvailable(rewardAdsRequirement.availableControl, requirementValue);
                    }
                    break;
                case IAPRequirement:
                    if (requirement is IapRequirement iapRequirement)
                    {
                        iapRequirement.idIap = productId;
                    }
                    break;
                default:
                    BaseItem baseItem = baseItemConfig.FirstOrDefault(x => x.Key == requirementType).Value;
                    if (baseItem != null && requirement is ItemInventoryRequirement itemInventoryRequirement)
                    {
                        itemInventoryRequirement.item = baseItem;
                        itemInventoryRequirement.amount = requirementValue;
                    }
                    break;
            }
        }
        private void SetNumberTimeAvailable(IAvailableControl availableControl,int numberTime)
        {
            if (availableControl != null && availableControl is NumberTimeAvaiable numberTimeAvaiable)
            {
                numberTimeAvaiable.numberTime = numberTime;
            }
        }

        private void UpdateRequirementOptions(string[] requirementPairs, RequirementOptions requirementOptions)
        {
            if (requirementOptions == null) return;
            for(int i =0;i < requirementOptions.requirements.Count;i++)
            {
                if (i >= requirementPairs.Length) break;
                UpdateSingleRequirement(requirementPairs[i],"", requirementOptions.requirements[i]);
            }
        }

        public List<string> GetFeatures()
        {
            return new List<string>()
            {
                "Shop"
            };
        }

        public List<string> GetDesFeatures()
        {
             return new List<string>()
            {
                "Shop"
            };
        }

        public void LoadDatabase(string feature)
        {
#if UNITY_EDITOR

            switch (feature)
            {
                case "Shop":
                    LoadData();
                    break;
                default: break;
            }

#endif
        }
    }

}