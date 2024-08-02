using Sirenix.OdinInspector;
using Sirenix.Serialization;
using SpaceShip.Equipment;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IReward
    {
        public bool Claim();

        Sprite GetIcon();
        string GetText();
        string GetName();

        IReward Clone();
    }

    public interface IRewardQuantity
    {
        public int GetAmount();
    }
    
    [System.Serializable]
    public abstract class BaseReward : IReward
    {
        public bool advancedOptions;

        public virtual bool Claim()
        {
            return ClaimReward();
        }

        public abstract bool ClaimReward();

        public abstract Sprite GetIcon();
        public abstract string GetText();
        public abstract IReward Clone();
        public abstract string GetName();
    }

    [System.Serializable]
    public class SimpleReward : BaseReward,IRewardQuantity
    {
        public Sprite sprite;
        public int amount;
        public string name;
        public override bool ClaimReward()
        {
            Debug.Log("Nhan " + amount + " name");
            return true;
        }

        public override IReward Clone()
        {
            return new SimpleReward()
            {
                name = name,
                sprite = sprite,
                amount = amount,
            };
        }

        public override Sprite GetIcon()
        {
            return sprite;
        }

        public override string GetName()
        {
            return name;
        }

        public override string GetText()
        {
            return $"{amount}";
        }

        public int GetAmount()
        {
            return amount;
        }
    }
    
    [System.Serializable]
    public class RewardClaimEvent
    {
        public IReward reward;
    }

    [System.Serializable]
    public class AlterReward : BaseReward
    {
        [SerializeReference] public IReward mainReward;
        [SerializeReference] public IConditionReward conditionReward;

        public IReward GetCurrentReward()
        {
            if (conditionReward != null)
            {
                return conditionReward.GetReward(this);
            }

            return mainReward;
        }

        public override bool ClaimReward()
        {
            return conditionReward.Claim(this);
        }

        public override Sprite GetIcon()
        {
            return GetCurrentReward().GetIcon();
        }

        public override string GetText()
        {
            return GetCurrentReward().GetText();
        }

        public override IReward Clone()
        {
            return GetCurrentReward().Clone();
        }

        public override string GetName()
        {
            return GetCurrentReward().GetName();
        }
    }

    public interface IConditionReward
    {
        IReward GetReward(AlterReward alterReward);
        bool Claim(AlterReward alterReward);
    }

    public interface ICanBeSpecialReward
    {
        public bool IsSpecial();
    }

    [System.Serializable]
    public class DependTimeReward : IConditionReward
    {
        public IReward subReward;
        public string saveKey;
        public int time = 1;

        private int current = -1;

        public int Current
        {
            get
            {
                if (current == -1)
                {
                    current = GameDatabase.Instance.LoadData(saveKey, 0);
                }

                return current;
            }
            set { current = value; }
        }

        public IReward GetReward(AlterReward alterReward)
        {
            if (Current >= time)
            {
                return subReward;
            }

            return alterReward.mainReward;
        }

        public bool Claim(AlterReward alterReward)
        {
            var selectReward = GetReward(alterReward);
            if (selectReward.Equals(subReward))
            {
                Current = 0;
            }
            else
            {
                Current++;
            }

            GameDatabase.Instance.SaveData(saveKey, Current);
            return selectReward.Claim();
        }
    }


    [System.Serializable]
    public class ItemInventoryReward : BaseReward, ICanBeSpecialReward, IRewardCanModify, IMemoryLocation,IRewardQuantity
    {
        public BaseItem item;
        public int amount = 1;

        private string _locationCode;

        public string LocationCode
        {
            get
            {
                return _locationCode;
            }
            set
            {
                _locationCode = value;
            }
        }

        public int Amount
        {
            get
            {
                if (modifyReward != null)
                {
                    return modifyReward.GetAmount(amount);
                }

                return amount;
            }
        }

        [SerializeReference] public IExtendData extendData;
        protected Inventory Inventory => GameDatabase.Instance.playerDataVariable.Value.inventory;

        public override bool ClaimReward()
        {
            Inventory.AddItem(item, Amount, extendData);

            return true;
        }

        public override Sprite GetIcon()
        {
            return item.Icon;
        }

        public override string GetText()
        {
            //return $"x{StringUtils.convertMoneyAndAddText(Amount)}";
            return $"{StringUtils.convertMoneyAndAddText(Amount)}";
        }

        public override IReward Clone()
        {
            var r = new ItemInventoryReward() { item = this.item,modifyReward = modifyReward?.Clone(), amount = this.amount, extendData = this.extendData};
            r.LocationCode = _locationCode;
            return r;
        }

        public override string GetName()
        {
            return item.Name;
        }


        public bool IsSpecial()
        {
            return item is CharacterEquipmentItem;
        }


        [SerializeReference] [ShowIf("@advancedOptions")]
        public IModifyReward modifyReward;

        public void SetModifyCtrl(IModifyReward modifyRewardCtrl)
        {
            this.modifyReward = modifyRewardCtrl;
        }

        public IModifyReward GetModifyCtrl()
        {
            return modifyReward;
        }

        public void SetLocation(string location)
        {
            LocationCode = location;
        }

        public int GetAmount()
        {
            return Amount;
        }
    }

    public interface MultiReward
    {
        List<IReward> ExtractRewards();
    }

    [System.Serializable]
    public class PackageReward : BaseReward, MultiReward, IRewardCanModify, IMemoryLocation,IRewardQuantity
    {
        public ItemPackage item;
        public int amount = 1;

        public int Amount
        {
            get
            {
                if (modifyReward != null)
                {
                    return modifyReward.GetAmount(amount);
                }

                return amount;
            }
        }

        private List<IReward> extractRewards;

        [Tooltip("If true repeat extract by amount")]
        public bool extractByAmount;

        public List<bool> subLevelExtractByAmount;

        public ItemPackage ItemPackage => item as ItemPackage;
        [HideInInspector] public bool IsLockReward;

        public override bool ClaimReward()
        {
            foreach (var r in extractRewards)
            {
                r.Claim();
            }

            IsLockReward = false;

            return true;
        }
      
        public override Sprite GetIcon()
        {
            return item.Icon;
        }

        public override string GetText()
        {
            return $"x{StringUtils.convertMoneyAndAddText(Amount)}";
        }

        private const string KEY_APPEND_CHAR = "+";
        public List<IReward> ExtractRewards()
        {
            if (IsLockReward && extractRewards.Count > 0) return extractRewards;
            Dictionary<string, int> groupDict = new Dictionary<string, int>();
            List<BaseItem> memoryItems = new List<BaseItem>();
            extractRewards = new List<IReward>();
            for (int i = 0; i < Amount; i++)
            {
                var extract = ItemPackage.Extract();

                foreach (var e in extract)
                {
                    var key = e.item.ID + KEY_APPEND_CHAR + e.rarityID;
                    memoryItems.Add(e.item);
                    if (!groupDict.Keys.Contains(key))
                    {
                        groupDict.Add(key, 0);
                    }

                    groupDict[key] += e.quantity *
                                      (extractByAmount ? 1 : Amount); //multi result by amount if only extract one time
                    // var newItemReward = new ItemInventoryReward()
                    // {
                    //     item = e.item,
                    //     amount = e.quantity *
                    //              (extractByAmount ? 1 : amount) //multi result by amount if only extract one time
                    // };
                    // if (e.item is EquipmentItem)
                    // {
                    //     newItemReward.extendData = new ItemInstance();
                    //     newItemReward.extendData.Rank = e.rank;
                    // }

                    // extractRewards.Add(newItemReward);
                }

                if (!extractByAmount)
                {
                    break;
                }
            }

            int countPackage = 0;
            foreach (var r in groupDict)
            {
                var itemData = memoryItems.FirstOrDefault(x => x.ID == r.Key.Split(KEY_APPEND_CHAR)[0]);
                IReward newItemReward = null;
                switch (itemData)
                {
                    case ItemPackage ip:
                        newItemReward = new PackageReward()
                        {
                            amount = r.Value,
                            item = ip,
                            extractByAmount = subLevelExtractByAmount?.Count > countPackage
                                ? subLevelExtractByAmount[countPackage]
                                : extractByAmount
                        };
                        countPackage++;
                        extractRewards.Add(newItemReward);
                        break;
                    default:
                        int slotNeed = itemData.weightInventory == 0
                            ? 1
                            : (Mathf.CeilToInt(r.Value / (1f / itemData.weightInventory)));
                        int remainQty = r.Value;
                        for (int i = 0; i < slotNeed; i++)
                        {
                            int canAdd = slotNeed == 1 ? r.Value : Mathf.FloorToInt(1f / itemData.weightInventory);
                            canAdd = canAdd <= remainQty ? canAdd : remainQty;
                            remainQty -= canAdd;
                            newItemReward = new ItemInventoryReward()
                            {
                                amount = canAdd,
                                item = itemData
                            };
                            if (itemData is CharacterEquipmentItem)
                            {
                                var equipReward = newItemReward as ItemInventoryReward;
                                equipReward.extendData = new ItemInstance();
                                equipReward.extendData.Rarity = r.Key.Split(KEY_APPEND_CHAR)[1];
                            }

                            extractRewards.Add(newItemReward);
                        }

                        break;
                }
            }

            SetLocationRewards();
            return extractRewards;
        }


        private void SetLocationRewards()
        {
            if (extractRewards == null) return;
            foreach (var r in extractRewards)
            {
                (r as IMemoryLocation)?.SetLocation(locationCode);
            }
        }

        public override IReward Clone()
        {
            return new PackageReward()
            {
                item = this.item, amount = this.amount,modifyReward = modifyReward?.Clone(), extractByAmount = this.extractByAmount,
                IsLockReward = this.IsLockReward, locationCode = locationCode
            };
        }

        public override string GetName()
        {
            return item.Name;
        }


        [SerializeReference] [ShowIf("@advancedOptions")]
        public IModifyReward modifyReward;

        public void SetModifyCtrl(IModifyReward modifyRewardCtrl)
        {
            this.modifyReward = modifyRewardCtrl;
        }

        public IModifyReward GetModifyCtrl()
        {
            return modifyReward;
        }

        private string locationCode;

        public void SetLocation(string location)
        {
            locationCode = location;
            SetLocationRewards();
        }

        public int GetAmount()
        {
            return Amount;
        }
    }

    [System.Serializable]
    public class EmptyReward : BaseReward
    {
        public string name;
        public string text;
        public Sprite icon;

        public override bool ClaimReward()
        {
            return true;
        }

        public override Sprite GetIcon()
        {
            return icon;
        }

        public override string GetText()
        {
            return text;
        }

        public override IReward Clone()
        {
            return new EmptyReward()
            {
                name = name,
                text = text,
                icon = icon
            };
        }

        public override string GetName()
        {
            return name;
        }
    }

    [System.Serializable]
    public class ListReward : EmptyReward, MultiReward, IMemoryLocation
    {
        [SerializeReference] public List<IReward> rewards = new();

        public override bool ClaimReward()
        {
            foreach (var reward in rewards)
            {
                reward.Claim();
            }

            return true;
        }


        public override IReward Clone()
        {
            return new ListReward()
            {
                rewards = rewards
            };
        }


        public List<IReward> ExtractRewards()
        {
            return rewards;
        }

        public void SetLocation(string location)
        {
            foreach (var reward in rewards)
            {
                (reward as IMemoryLocation)?.SetLocation(location);
            }
        }
    }

    [System.Serializable]
    public class CustomReward : EmptyReward
    {
        [SerializeReference] public IClaimRewardAction claimAction;

        public override bool Claim()
        {
            if (claimAction != null) return claimAction.Claim();
            return true;
        }


        public override IReward Clone()
        {
            return new CustomReward()
            {
                icon = icon,
                text = text,
                claimAction = claimAction?.Clone()
            };
        }
    }

    public interface IClaimRewardAction
    {
        bool Claim();

        public IClaimRewardAction Clone();
    }

    public interface IRewardDependStage
    {
        void ApplyStageResult(int resultStage);

        bool IsCanApplyResultStage();
    }

    public interface IExtendDataReward
    {
    }

    [System.Serializable]
    public class ExtendDataBonusStage : IExtendDataReward
    {
    }

    public interface IRewardCanModify : IReward
    {
        public void SetModifyCtrl(IModifyReward modifyRewardCtrl);
        public IModifyReward GetModifyCtrl();
    }

    public interface IModifyReward
    {
        int GetAmount(int amount);

        public IModifyReward Clone();
    }


    [System.Serializable]
    public class RewardWithAvailableCtrl : BaseReward
    {
        [SerializeReference] public IReward reward;
        [SerializeReference] public IAvailableControl availableControl;

        public bool IsAvailable()
        {
            return availableControl?.IsAvaiable(string.Empty) ?? true;
        }

        public override bool ClaimReward()
        {
            if (IsAvailable())
            {
                return reward.Claim();
            }

            return false;
        }

        public override Sprite GetIcon()
        {
            return reward.GetIcon();
        }

        public override string GetText()
        {
            return reward.GetText();
        }

        public override IReward Clone()
        {
            return new RewardWithAvailableCtrl()
            {
                reward = reward.Clone(),
                availableControl = (IAvailableControl)SerializationUtility.CreateCopy(availableControl)
            };
        }

        public override string GetName()
        {
            return reward.GetName();
        }
    }
}