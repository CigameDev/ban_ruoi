using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BehaviorDesigner.Runtime;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.Utilities;
using UnityEngine;
using ZUnityIAP;
using static Spine.Unity.Examples.SpineboyFootplanter;

namespace SpaceShip.Core
{
	
	public interface IRequirement
    {
        bool IsMeetRequirement(RequirementCheck target);
        bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed);
        Sprite GetIcon();
        string GetTextCost();

        void Reset();
        double GetTimeRemainAvailable();

        public void RegisterSuccessFillAction(Action callback);
        public void UnRegisterSuccessFillAction(Action callback);
        public void RegisterMeetRequireChanged(Action callback);
        public void UnRegisterMeetRequireChanged(Action callback);

        public string GetStateKey();
        bool IsSame(IRequirement requirementCheck);
    }

    public interface IRequireSwitch
    {
        public IRequirement GetActiveRequirement();

        public List<IRequirement> GetAllRequirements();
    }


    [System.Serializable]
    public abstract class BaseRequirement : IRequirement
    {
        // [HideInInspector] 
        public bool isNotify = false;

        public virtual bool IsNotify
        {
            get { return isNotify; }
            set
            {
                isNotify = value;
                OnChangedNotifyStatus?.Invoke();
            }
        }

        public Action OnChangedNotifyStatus;

        [SerializeReference] public IControlRequirementDisplay controlRequirementDisplay;
        public Action callbackSuccessRequirement;
        public Action callbackMeetRequireChanged;
        [SerializeReference] public IAvailableControl availableControl;

        public virtual bool IsMeetRequirement(RequirementCheck target)
        {
            return availableControl?.IsAvailableCurrent() ?? true;
        }

        public abstract bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed);

        public Sprite GetIcon()
        {
            if (controlRequirementDisplay != null)
            {
                return controlRequirementDisplay.GetIcon(this);
            }

            return GetIconRequirement();
        }

        public string GetTextCost()
        {
            if (controlRequirementDisplay != null)
            {
                return controlRequirementDisplay.GetTextCost(this);
            }

            return GetTextCostRequirement();
        }

        protected virtual void OnSuccessRequirement(RequirementCheck target)
        {
            availableControl?.OnBeforeClaimProduct();
            callbackSuccessRequirement?.Invoke();
            callbackMeetRequireChanged?.Invoke();
        }

        public abstract Sprite GetIconRequirement();
        public abstract string GetTextCostRequirement();
        public abstract void Reset();

        public double GetTimeRemainAvailable()
        {
            return availableControl?.GetRemainTime() ?? 0;
        }

        public void RegisterSuccessFillAction(Action callback)
        {
            callbackSuccessRequirement += callback;
        }

        public void UnRegisterSuccessFillAction(Action callback)
        {
            callbackSuccessRequirement -= callback;
        }

        public virtual void RegisterMeetRequireChanged(Action callback)
        {
            callbackMeetRequireChanged += callback;
        }

        public virtual void UnRegisterMeetRequireChanged(Action callback)
        {
            callbackMeetRequireChanged -= callback;
        }

        public abstract string GetStateKey();
        public abstract bool IsSame(IRequirement requirementCheck);
    }

    public class FreeRequirement : BaseRequirement
    {
        public override bool IsMeetRequirement(RequirementCheck target)
        {
            return base.IsMeetRequirement(target);
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            OnSuccessRequirement(target);
            onSuccess?.Invoke(true);
            return true;
        }


        public override Sprite GetIconRequirement()
        {
            return null;
        }

        public override string GetTextCostRequirement()
        {
            return "Free";
        }

        public override void Reset()
        {
            if(availableControl != null)
            {
                availableControl.Reset();
            }
        }

        public override string GetStateKey()
        {
            return "free";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            return requirementCheck is FreeRequirement;
        }
    }


    [System.Serializable]
    public class ItemInventoryRequirement : BaseRequirement
    {
        public BaseItem item;
        public int amount;

        protected Inventory Inventory => GameDatabase.Instance.playerDataVariable.Value.inventory;
        // protected Inventory Inventory => GameGlobalManager.Instance.playerDataVariable.Value.Inventory;

        public override bool IsMeetRequirement(RequirementCheck target)
        {
            return base.IsMeetRequirement(target) && Inventory.GetQuantity(item) >= amount;
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            if (IsMeetRequirement(target))
            {
                if (callbackMeetRequireChanged != null)
                {
                    ignoreMeetChanged = true;
                }

                OnSuccessRequirement(target);
                onSuccess?.Invoke(true);
                return true;
            }

            onFailed?.Invoke();
            return false;
        }

        protected override void OnSuccessRequirement(RequirementCheck target)
        {
            base.OnSuccessRequirement(target);
            Inventory.RemoveItem(Inventory.AddItem(item, 0), amount);
        }

        public override Sprite GetIconRequirement()
        {
            return item.Icon;
        }

        public override string GetTextCostRequirement()
        {
            return $"x{StringUtils.convertMoneyAndAddText(amount)}";
        }

        public override void Reset()
        {
            if (availableControl != null)
            {
                availableControl.Reset();
            }
        }

        public override string GetStateKey()
        {
            return "item";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            return requirementCheck is ItemInventoryRequirement itemInventoryRequirement &&
                   itemInventoryRequirement.item.ID == item.ID
                   && itemInventoryRequirement.amount == amount;
        }

        private int countMeetRequireChangedCallback;
        private bool ignoreMeetChanged = false;

        public override void RegisterMeetRequireChanged(Action callback)
        {
            base.RegisterMeetRequireChanged(callback);
            countMeetRequireChangedCallback++;
            if (countMeetRequireChangedCallback == 1)
            {
                Inventory.onInventoryChangeEvent += OnInventoryChanged;
            }
        }

        private void OnInventoryChanged(BehaviorInventoryEvent obj)
        {
            if (obj.inventory == Inventory)
            {
                if (obj.currentSlot.GetItem() == item && obj.previousQuantity != obj.currentSlot.quantity)
                {
                    if (ignoreMeetChanged)
                    {
                        ignoreMeetChanged = false;
                        return;
                    }

                    callbackMeetRequireChanged?.Invoke();
                }
            }
        }

        public override void UnRegisterMeetRequireChanged(Action callback)
        {
            base.UnRegisterMeetRequireChanged(callback);
            countMeetRequireChangedCallback--;
            countMeetRequireChangedCallback = Math.Max(countMeetRequireChangedCallback, 0);
            if (countMeetRequireChangedCallback == 0)
            {
                Inventory.onInventoryChangeEvent -= OnInventoryChanged;
            }
        }
    }

    [System.Serializable]
    public class RewardAdsRequirement : BaseRequirement
    {
        [MinValue(1)] public int numberRequirement = 1;
        [HideInInspector] public int accumNumber;

        public override bool IsMeetRequirement(RequirementCheck target)
        {
            Debug.Log("Reward Ads " + accumNumber + "   " + numberRequirement);
            return base.IsMeetRequirement(target) && accumNumber < numberRequirement
                // && GameGlobalManager.IsRewardAdsReady
                ;
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            GameGlobalManager.ShowRewardAdsProxy(target?.target?.ToString() ?? string.Empty, () =>
            {
                accumNumber++;
                bool result = accumNumber >= numberRequirement;
                if (result)
                {
                    Reset();
                    OnSuccessRequirement(target);
                }

                onSuccess(result);
            }, onFailed, onFailed);
            return true;
        }

        protected override void OnSuccessRequirement(RequirementCheck target)
        {
            base.OnSuccessRequirement(target);
        }

        public override Sprite GetIconRequirement()
        {
            // return GlobalVariables.Instance.iconAds;
            if(controlRequirementDisplay != null)
            {
                return controlRequirementDisplay.GetIcon(this);
            }    
            return null;

           
        }

        public override string GetTextCostRequirement()
        {
            //return "Free";
            return "Watch Ads";
        }

        public override void Reset()
        {
            accumNumber = 0;
            if (availableControl != null)
            {
                availableControl.Reset();
            }
        }

        public override string GetStateKey()
        {
            return "ads";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            return requirementCheck is RewardAdsRequirement rewardsAds &&
                   rewardsAds.numberRequirement == numberRequirement;
        }
    }

    [System.Serializable]
    public class IapRequirement : BaseRequirement
    {
//        #region Editor

//#if UNITY_EDITOR

//        private IEnumerable TreeStatView
//        {
//            get
//            {
//                var stats = new ValueDropdownList<string>();
//                foreach (var product in IAPConfig.instance.IapProductsTemplate)
//                {
//                    stats.Add(new ValueDropdownItem<string>()
//                    {
//                        Text = product.inAppId,
//                        Value = product.inAppId
//                    });
//                }

//                return stats;
//            }
//        }

//        [ValueDropdown("TreeStatView", NumberOfItemsBeforeEnablingSearch = 5)]
//#endif

//        #endregion

        public string idIap;


        public override bool IsMeetRequirement(RequirementCheck target)
        {
            //return base.IsMeetRequirement(target) && IAPConfig.Instance.IsMeetRequired(idIap);
            return true;
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            OnSuccessRequirement(target);
            //return IAPConfig.Instance.DoPurchase(idIap, onSuccess, onFailed, this);

            Action<bool, string> purchaseCallback = (success, message) =>
            {
                if (success)
                {
                    onSuccess?.Invoke(true);
                }
                else
                {
                    onFailed?.Invoke();
                }
            };

            IAPManager.instance.Buy(idIap, purchaseCallback);
            return true;
        }

        public override Sprite GetIconRequirement()
        {
            return null;
        }

        public override string GetTextCostRequirement()
        {
            return IAPManager.instance.GetPriceStringById(idIap);
        }

        public override void Reset()
        {
        }

        public override string GetStateKey()
        {
            return "iap";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            return requirementCheck is IapRequirement iapRequirement && iapRequirement.idIap == idIap;
        }


        public bool IsPermanentCannotPurchase()
        {
            //return IAPConfig.Instance.IsPermanentCannotPurchase(idIap);
            return IAPManager.instance.IsPermanentCannotPurchase(idIap);
        }

        public void CancelWaitResponse()
        {
            //IAPConfig.Instance.CancelWaitResponse(idIap, this);
            IAPManager.instance.CancelWaitResponse(idIap, this);
        }
    }

    [System.Serializable]
    public class RequirementOptions : BaseRequirement, IRequireSwitch
    {
        [SerializeReference] public List<IRequirement> requirements;

        private IRequirement activeRequirement;

        private IRequirement ActiveRequiement
        {
            get
            {
                //if (activeRequirement == null)
                //{
                //    activeRequirement = requirements[0];
                //}

                //Chien hm
                activeRequirement = requirements.FirstOrDefault(x => x.IsMeetRequirement(null));
                if(activeRequirement == null && requirements.Any())
                {
                    activeRequirement = requirements.Last();
                }
                return activeRequirement;
            }
        }

        public override bool IsMeetRequirement(RequirementCheck target)
        {
            return base.IsMeetRequirement(target) && ActiveRequiement.IsMeetRequirement(target);
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            return ActiveRequiement.FillRequirement(target, onSuccess, onFailed);
        }

        public override Sprite GetIconRequirement()
        {
            return ActiveRequiement.GetIcon();
        }

        public override string GetTextCostRequirement()
        {
            return ActiveRequiement.GetTextCost();
        }

        public override void Reset()
        {
            activeRequirement = null;
            foreach(var requirement in requirements)
            {
                if(requirement is BaseRequirement baseRequirement)
                {
                    baseRequirement.Reset();
                }    
            }
        }

        public override string GetStateKey()
        {
            return "options";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            if (requirementCheck is not RequirementOptions requirementOptions) return false;
            for (int i = 0; i < requirements.Count; i++)
            {
                if (requirementOptions.requirements.Count <= i ||
                    !requirementOptions.requirements[i].IsSame(requirements[i])) return false;
            }

            return true;
        }

        public void SetActiveRequirement(int index)
        {
            activeRequirement = requirements[index];
        }

        public IRequirement GetOptionAvailable(RequirementCheck target)
        {
            return requirements.FirstOrDefault(x => x.IsMeetRequirement(target));
        }

        public IRequirement GetActiveRequirement()
        {
            return ActiveRequiement;
        }

        public List<IRequirement> GetAllRequirements()
        {

            return requirements;
        }
    }

    [System.Serializable]
    public class AlterRequirement : BaseRequirement, IRequireSwitch
    {
        public override bool IsNotify
        {
            get
            {
                if (ActiveRequiement is BaseRequirement baseRequirement)
                {
                    return baseRequirement.IsNotify;
                }

                return isNotify;
            }
            set
            {
                if (ActiveRequiement is BaseRequirement baseRequirement)
                {
                    baseRequirement.IsNotify = value;
                    return;
                }

                isNotify = value;
            }
        }

        [SerializeReference] public IRequirement mainRequirement;
        [SerializeReference] public IRequirement alterRequirement;
        private IRequirement activeRequirement;

        private IRequirement ActiveRequiement
        {
            get
            {
                if (mainRequirement.IsMeetRequirement(null))
                {
                    activeRequirement = mainRequirement;
                }
                else if (alterRequirement.IsMeetRequirement(null))
                {
                    activeRequirement = alterRequirement;
                }
                else
                {
                    //activeRequirement = mainRequirement;
                    activeRequirement = alterRequirement;//chienhm
                }

                return activeRequirement;
            }
        }

        public override bool IsMeetRequirement(RequirementCheck target)
        {
            return base.IsMeetRequirement(target) &&
                   (mainRequirement.IsMeetRequirement(target) || alterRequirement.IsMeetRequirement(target));
        }

        public override bool FillRequirement(RequirementCheck target, Action<bool> onSuccess, Action onFailed)
        {
            return ActiveRequiement.FillRequirement(target, onSuccess, onFailed);
        }


        public override Sprite GetIconRequirement()
        {
            return ActiveRequiement.GetIcon();
        }

        public override string GetTextCostRequirement()
        {
            return ActiveRequiement.GetTextCost();
        }

        public override void Reset()
        {
            mainRequirement.Reset();
            alterRequirement.Reset();
            activeRequirement = null;
        }

        public override string GetStateKey()
        {
            return "alter";
        }

        public override bool IsSame(IRequirement requirementCheck)
        {
            if (requirementCheck is not AlterRequirement alterRequirementCheck) return false;
            return mainRequirement.IsSame(alterRequirementCheck.mainRequirement) &&
                   alterRequirement.IsSame(alterRequirementCheck.alterRequirement);
        }

        public override void RegisterMeetRequireChanged(Action callback)
        {
            base.RegisterMeetRequireChanged(callback);
            mainRequirement.RegisterMeetRequireChanged(callback);
            alterRequirement.RegisterMeetRequireChanged(callback);
        }

        public override void UnRegisterMeetRequireChanged(Action callback)
        {
            base.UnRegisterMeetRequireChanged(callback);
            mainRequirement.UnRegisterMeetRequireChanged(callback);
            alterRequirement.UnRegisterMeetRequireChanged(callback);
        }

        public IRequirement GetActiveRequirement()
        {
            return ActiveRequiement;
        }

        public List<IRequirement> GetAllRequirements()
        {
            return new List<IRequirement>() { mainRequirement, alterRequirement };
        }
    }

    [System.Serializable]
    public class RequirementCheck
    {
        public object target;
        public int quantity;
        public string locationCode;
    }

    public interface IControlRequirementDisplay
    {
        Sprite GetIcon(BaseRequirement requirement);
        string GetTextCost(BaseRequirement requirement);
    }
   
    //[System.Serializable]
    //public class ItemRequirementCountDisplay : IControlRequirementDisplay, ICtrlBtnDisplay
    //{
    //    public Sprite GetIcon(BaseRequirement requirement)
    //    {
    //        return requirement.GetIconRequirement();
    //    }

    //    public string GetTextCost(BaseRequirement requirement)
    //    {
    //        if (requirement is ItemInventoryRequirement itemReq)
    //        {
    //            var curQty = UIConstants
    //                .FindSlotInventory(GlobalVariables.Instance.playerDataVariable.Value.Inventory, itemReq.item)
    //                ?.quantity ?? 0;
    //            return $"{curQty}/{itemReq.amount}";
    //        }

    //        return requirement.GetTextCost();
    //    }

    //    public void OnDisplay(RequirementBtn btn)
    //    {
    //        btn.txtRequirement.alignment = TextAlignmentOptions.Center;
    //    }
    //}
    
    public interface IAvailableControl
    {
        // void OnProductInit(ProductInfo product);
        bool IsAvailableCurrent();

        void OnBeforeClaimProduct();
        void OnAfterClaimedProduct();

        float GetRemainTime();
        bool IsAvaiable(string idIap);

        void Reset();
    }

    [System.Serializable]
    public class NumberTimeAvaiable : IAvailableControl
    {
        public int numberTime = 1;
        public string idSave;
        private int currentTime = -1;
        [SerializeReference]
        public IAvailableControl availableControl;

        public int CurrentTime
        {
            get
            {
                if (currentTime == -1)
                {
                    currentTime = GameDatabase.Instance.LoadData(idSave + "_number", 0);
                    if (availableControl != null && availableControl.IsAvailableCurrent())
                    {
                        currentTime = 0;
                    }
                }

                return currentTime;
            }
            private set { currentTime = value; }
        }

        //public void OnProductInit(ProductInfo product)
        //{
        //}

        public bool IsAvailableCurrent()
        {
            if (CurrentTime >= numberTime && availableControl != null && availableControl.GetRemainTime() <= 0)
            {
                CurrentTime = 0;
                GameDatabase.Instance.SaveData(idSave + "_number", CurrentTime);
                ES3.Save(idSave + "_number", CurrentTime);
            }
            return CurrentTime < numberTime;
        }

        public void OnBeforeClaimProduct()
        {
            CurrentTime++;
            if (CurrentTime == 1)
            {
                availableControl?.OnBeforeClaimProduct();
            }

            GameDatabase.Instance.SaveData(idSave + "_number", CurrentTime);
             ES3.Save(idSave + "_number", CurrentTime);
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            return availableControl?.GetRemainTime() ?? 0;
        }

        public bool IsAvaiable(string idIap)
        {
            return IsAvailableCurrent();
        }

        public void Reset()
        {
            CurrentTime = 0;
            GameDatabase.Instance.SaveData(idSave + "_number", CurrentTime);
            ES3.Save(idSave + "_number", CurrentTime);
        }
    }

    [System.Serializable]
    public class LocalDailyAvailableControl : IAvailableControl
    {
        public int numberDay = 1;
        public string idSave;

        //public void OnProductInit(ProductInfo product)
        //{
        //}

        public bool IsAvailableCurrent()
        {
            return GetRemainTime() <= 0;
            // var transitionInfo = ES3.LoadString(idSave + "_lastTimePurchase", string.Empty);
            // DateTime dateTime = DateTime.MinValue;
            // DateTime.TryParse(transitionInfo, out dateTime);
            // if (dateTime == DateTime.MinValue ||
            //     GetPureDate(dateTime).AddDays(numberDay) < TimeManager.UtcNow)
            // {
            //     return true;
            // }
            //
            // return false;
        }

        private DateTime GetPureDate(DateTime origin)
        {
            return DateTime.ParseExact(origin.ToString("MM:dd:yyyy"), "MM:dd:yyyy", null);
        }

        public void OnBeforeClaimProduct()
        {
            //GameDatabase.Instance.SaveData(idSave + "_lastTimePurchase",
            //    TimeManager.UtcNow.ToString(CultureInfo.InvariantCulture));

            GameDatabase.Instance.SaveData(idSave + "_lastTimePurchase",
                WorldTimeAPI.Instance.GetTimeNow().ToString(CultureInfo.InvariantCulture));
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            var transitionInfo = GameDatabase.Instance.LoadString(idSave + "_lastTimePurchase", string.Empty);
            DateTime dateTime = DateTime.MinValue;
            DateTime.TryParse(transitionInfo, out dateTime);
            if (dateTime == DateTime.MinValue) return 0;

            //double distanceTime = (GetPureDate(dateTime).AddDays(numberDay) - TimeManager.UtcNow).TotalSeconds;
            double distanceTime = (GetPureDate(dateTime).AddDays(numberDay) - WorldTimeAPI.Instance.GetTimeNow()).TotalSeconds;
            return (float)distanceTime;
        }

        public bool IsAvaiable(string idIap)
        {
            return GetRemainTime() <= 0;
        }

        public void Reset()
        {
            
        }
    }

    [System.Serializable]
    public class LocalItemAvailableControl : IAvailableControl
    {
        public float timePeriod; //<0 indicate one time only
        public string idSave;
        private DateTime _lastTime = DateTime.MinValue;

        //public void OnProductInit(ProductInfo product)
        //{
        //}

        public bool IsAvailableCurrent()
        {
            if (timePeriod < 0 && _lastTime != DateTime.MinValue)
            {
                return false;
            }
            return GetRemainTime() <= 0;
            // var transitionInfo = ES3.LoadString(idSave + "_lastTimePurchase", string.Empty);
            // DateTime dateTime = DateTime.MinValue;
            // DateTime.TryParse(transitionInfo, out dateTime);
            // if ((TimeManager.UtcNow - dateTime).TotalSeconds > timePeriod)
            // {
            //     return true;
            // }
            //
            // return false;
        }

        public void OnBeforeClaimProduct()
        {
            GameDatabase.Instance.SaveData(idSave + "_lastTimePurchase",
                 WorldTimeAPI.Instance.GetTimeNow().ToString(CultureInfo.InvariantCulture));
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            var transitionInfo = GameDatabase.Instance.LoadString(idSave + "_lastTimePurchase", string.Empty);
            DateTime.TryParse(transitionInfo, out _lastTime);
            double distanceTime = (_lastTime.AddSeconds(timePeriod) - WorldTimeAPI.Instance.GetTimeNow()).TotalSeconds;
            if (distanceTime > timePeriod)
            {
                return -1;
            }

            return (float)distanceTime;
        }

        public bool IsAvaiable(string idIap)
        {
            return IsAvailableCurrent();
        }

        public void Reset()
        {
            
        }
    }

    /*[System.Serializable]
    public class LocalDailyAvailableControl : IAvailableControl
    {
        public int numberDay = 1;
        public string idSave;

        public void OnProductInit(ProductInfo product)
        {
        }

        public bool IsAvailableCurrent()
        {
            return GetRemainTime() <= 0;
            // var transitionInfo = ES3.LoadString(idSave + "_lastTimePurchase", string.Empty);
            // DateTime dateTime = DateTime.MinValue;
            // DateTime.TryParse(transitionInfo, out dateTime);
            // if (dateTime == DateTime.MinValue ||
            //     GetPureDate(dateTime).AddDays(numberDay) < TimeManager.UtcNow)
            // {
            //     return true;
            // }
            //
            // return false;
        }

        private DateTime GetPureDate(DateTime origin)
        {
            return DateTime.ParseExact(origin.ToString("MM:dd:yyyy"), "MM:dd:yyyy", null);
        }

        public void OnBeforeClaimProduct()
        {
            GlobalVariables.Instance.SaveData(idSave + "_lastTimePurchase",
                TimeManager.UtcNow.ToString(CultureInfo.InvariantCulture));
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            var transitionInfo = GlobalVariables.Instance.LoadString(idSave + "_lastTimePurchase", string.Empty);
            DateTime dateTime = DateTime.MinValue;
            DateTime.TryParse(transitionInfo, out dateTime);
            if (dateTime == DateTime.MinValue) return 0;

            double distanceTime = (GetPureDate(dateTime).AddDays(numberDay) - TimeManager.UtcNow).TotalSeconds;
            return (float)distanceTime;
        }

        public bool IsAvaiable(string idIap)
        {
            return GetRemainTime() <= 0;
        }
    }

    public interface IDependSubscription
    {
        DateTime GetTimeExprire();
        void UpdateTimeExprire(DateTime dateTimeAvailable);
    }

    [System.Serializable]
    public class StarterAvailableControl : IAvailableControl
    {
        public const string SAVE_KEY_STARTER_PACK = "limitStarterPack";
        public float Duration => GlobalVariables.Instance.timeStarterPack;
        [NonSerialized] private DateTime startTime;
        [NonSerialized] private bool isInit;

        public void OnProductInit(ProductInfo product)
        {
            LoadData();
        }

        private void LoadData()
        {
            if (isInit) return;
            isInit = true;
            startTime = GlobalVariables.Instance.LoadData(SAVE_KEY_STARTER_PACK, DateTime.MinValue);
            if (startTime == DateTime.MinValue)
            {
                startTime = TimeManager.UtcNow;
                GlobalVariables.Instance.SaveData(SAVE_KEY_STARTER_PACK, startTime);
            }
        }

        public bool IsAvailableCurrent()
        {
            LoadData();
            if (startTime == DateTime.MaxValue) return false;
            
            Debug.Log($"PurchaseOfferConfig Check Condition Starter Pack {startTime.AddSeconds(Duration)} {startTime.AddSeconds(Duration) > TimeManager.UtcNow}");
            return startTime.AddSeconds(Duration) > TimeManager.UtcNow;
        }

        public void OnBeforeClaimProduct()
        {
            // ES3.Save(saveKey, DateTime.MaxValue); 
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            LoadData();
            return (float)(startTime.AddSeconds(Duration) - TimeManager.UtcNow).TotalSeconds;
        }

        public bool IsAvaiable(string idIap)
        {
            return IsAvailableCurrent();
        }
    }

    [System.Serializable]
    public class SubscriptionAvailableControl : IAvailableControl
    {
        private DateTime dateTimeAvailable = DateTime.MaxValue;
        private ProductInfo _product;

        public string[] actionBindingID;

        public void OnProductInit(ProductInfo product)
        {
            _product = product;
            ValidateTimeRemain();
            foreach (var action in actionBindingID)
            {
                ValidTimeAction(action);
            }
        }

        private void ValidTimeAction(string actionId)
        {
            if (!string.IsNullOrWhiteSpace(actionId))
            {
                var action = GlobalVariables.Instance.playerDataVariable.Value.AppStartActionsList
                    .FirstOrDefault(x =>
                        x is IDependSubscription &&
                        x.GetID() == actionId) as IDependSubscription;
                if (action != null)
                {
                    action.UpdateTimeExprire(dateTimeAvailable);
                }
            }
        }

        private void ValidateTimeRemain()
        {
            if (_product.IsSubscription())
            {
                dateTimeAvailable = _product.GetExpireDate() ??DateTime.MinValue;
            }
            else
            {
                dateTimeAvailable = DateTime.MinValue;
            }

            Debug.Log($"SubscriptionAvailableControl ValidateTimeRemain {GetRemainTime()} {dateTimeAvailable}");
        }

        public bool IsAvailableCurrent()
        {
            return dateTimeAvailable < DateTime.Now;
        }

        public void OnBeforeClaimProduct()
        {
            ValidateTimeRemain();
            var action = GlobalVariables.Instance.playerDataVariable.Value.AppStartActionsList
                .FirstOrDefault(x =>
                    x is IDependSubscription &&
                    x.GetID() == actionBindingID[0]) as IDependSubscription;
            if (action != null)
            {
                Debug.Log(
                    $"iap test OnAfterClaimedProduct {action?.GetTimeExprire()}/{action}/{action.GetTimeExprire().Subtract(WorldTimeAPI.Instance.GetCurrentDateTime()).TotalSeconds}");
                dateTimeAvailable = action.GetTimeExprire();
            }
        }

        public void OnAfterClaimedProduct()
        {
        }

        public float GetRemainTime()
        {
            Debug.Log($"iap test GetRemainTime {dateTimeAvailable}");
            if (dateTimeAvailable == DateTime.MinValue) return 0;
            if (dateTimeAvailable == DateTime.MaxValue) return -1;

            return
                (float)(dateTimeAvailable - WorldTimeAPI.Instance.GetCurrentDateTime()).TotalSeconds;
        }

        public bool IsAvaiable(string idIap)
        {
            return IsAvailableCurrent();
        }

        [Button]
        private void DebugRemainTime()
        {
            Debug.Log($"SubscriptionAvailableControl {GetRemainTime()} {dateTimeAvailable}");
        }
    }*/
}