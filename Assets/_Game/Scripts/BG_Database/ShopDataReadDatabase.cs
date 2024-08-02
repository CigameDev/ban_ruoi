using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using SpaceShip.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
     fileName = "ShopDataReadDatabase.asset",
     menuName = "Database Load Data Handler/ShopDataReadDatabase",
     order = 120)]
    public class ShopDataReadDatabase : SerializedScriptableObject
    {
        private const string FreeRequirement = "Free";
        private const string AdsRequirement = "Ads";
        private const string IAPRequirement = "IAP";
        private List<IRequirement> requirements = new List<IRequirement>();
        public Dictionary<string, BaseItem> baseItemConfig;

        public ShopDataVariable shopDataVariable;
        public ListIAPItemVariable iapConfig;
        public IAPReadDatabase iapReadDatabase;

#if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            requirements.Clear();
            iapReadDatabase.LoadData();//Load IAP truoc khi load Shop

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
                    //string idIAP = item.Bgdb_productId;

                    string requirementDataString = item.Bgdb_Requirements;
                    if (!string.IsNullOrEmpty(requirementDataString))
                    {
                        if (pack.requirement != null)
                        {
                            string[] requirementPairs = requirementDataString.Split('|');
                            if (requirementPairs.Length == 1)
                            {
                                UpdateSingleRequirement(requirementPairs[0], pack.requirement);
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
                    else if(pack.requirement is IapRequirement iapRequirement )
                    {
                        // Nếu không có phần thưởng và là IAP
                        string[] requirementPairs = requirementDataString.Split('|');

                        if (requirementPairs.Length > 0)
                        {
                            string[] requirementData = requirementPairs[0].Split(';');

                            if (requirementData.Length > 1)
                            {
                                var iapItem = iapConfig.Value.items.FirstOrDefault(x => x.key == requirementData[1]);

                                if (iapItem != null)
                                {
                                    pack.rewards = PareReward(iapItem.rewards);
                                }
                                else
                                {
                                    Debug.LogError("IAP item not found for key: " + requirementData[1]);
                                }
                            }
                            else
                            {
                                Debug.LogError("Requirement data does not contain a valid key.");
                            }
                        }
                        else
                        {
                            Debug.LogError("Requirement pairs are empty.");
                        }
                    }    
                }
            }
        }
#endif

#if UNITY_EDITOR
        [Button]
        public void ResetShop()
        {
            if(requirements!= null && requirements.Count >0)
            {
                Debug.Log("Reset Requirement ");
                foreach(var r in requirements)
                {
                    r.Reset();
                }
            }    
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
                    return new PackageReward { item = itemPackage, amount = int.Parse(rewardData[1]) };
                }
                else
                {
                    return new ItemInventoryReward { item = baseItem, amount = int.Parse(rewardData[1]) };
                }
            }
            return null;
        }

        private void UpdateSingleRequirement(string requirementData, IRequirement requirement)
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
                        var iapItem = iapConfig.Value.items.FirstOrDefault(x => x.key == rqData[1]);
                        if(iapItem != null)
                        {
                            iapRequirement.idIap = iapItem.IdProduct;
                        }    
                        //iapRequirement.idIap = idIAP;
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
                UpdateSingleRequirement(requirementPairs[i], requirementOptions.requirements[i]);
            }
        }
    }

}