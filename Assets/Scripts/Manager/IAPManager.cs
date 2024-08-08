#if (UNITY_ANDROID || UNITY_IPHONE || UNITY_IOS) && !UNITY_EDITOR
#define RECEIPT_VALIDATION
#endif

using BehaviorDesigner.Runtime;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using SpaceShip.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;

#if RECEIPT_VALIDATION
using UnityEngine.Purchasing.Security;
#endif

namespace ZUnityIAP
{
    public class ProductId
    {
        public const string PackageNoAds = "com.doubletimes.art.puzzle.journey.remove_ads";
    }

    public class IAPManager : MonoBehaviour, IStoreListener
    {
        public static IAPManager instance;
        [SerializeField] ListIAPItemVariable listIAPItemVariable;
        [SerializeField] BaseItemNameConfig itemNameConfig;
        [SerializeField] GameEvent eventShowIAPBlocking, eventHideIAPBlocking;

        private List<Product> pendingProducts = new List<Product>();
        public static event Action<Product, string> OnProductPurchased;
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (GameDatabase.Instance.gameSettingSO)
            {
                SetIsTestIAP(GameDatabase.Instance.gameSettingSO.isTestIap);
            }
            if (listIAPItemVariable != null)
            {
                Init(listIAPItemVariable.nonConsumable, listIAPItemVariable.consumable, OnIAPInitialized);
            }

        }

        public List<string> productIdRestore = new List<string>();
        public GameEvent eventMakePurchase;

        private static IStoreController m_StoreController; // The Unity Purchasing system.
        private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.
        private IAppleExtensions m_AppleExtensions;
        private IGooglePlayStoreExtensions m_GooglePlayStoreExtensions;
        private ITransactionHistoryExtensions m_TransactionHistoryExtensions;

        private List<string> nonConsumableProducts = new List<string>();
        private List<string> consumableProducts = new List<string>();

        private Action<bool, string> callbackPay;
        private Action<bool> callbackInit;

        private string productId;

        private Dictionary<string, string> localPricesString = new Dictionary<string, string>();
        private Dictionary<string, decimal> localPrice = new Dictionary<string, decimal>();

        private bool isWaitForInit = false;
        private bool m_PurchaseInProgress;
        private bool m_IsGooglePlayStoreSelected;
        private bool m_IsAppleStoreSelected;
        private bool isTestIAP = false;


        private void OnIAPInitialized(bool success)
        {
            if (success)
            {
                Debug.Log("IAP initialization successful.");
            }
            else
            {
                Debug.Log("IAP initialization failed.");
            }
        }
        #region Init
        public void Init(List<string> nonConsumable, List<string> consumable, Action<bool> callback)
        {
            this.callbackInit = callback;

            var module = StandardPurchasingModule.Instance();
            m_IsGooglePlayStoreSelected = Application.platform == RuntimePlatform.Android && module.appStore == AppStore.GooglePlay;
            m_IsAppleStoreSelected = Application.platform == RuntimePlatform.IPhonePlayer && module.appStore == AppStore.AppleAppStore;
            // If we have already connected to Purchasing ...
            if (IsInitialized())
            {
                InvokeCallbackInitIAP(true);
                return;
            }

            this.nonConsumableProducts.AddRange(nonConsumable);

            this.consumableProducts.AddRange(consumable);

            // If we haven't set up the Unity Purchasing reference
            if (m_StoreController == null && !isWaitForInit)
            {
                isWaitForInit = true;
                // Begin to configure our connection to Purchasing
                try
                {
                    // Create a builder, first passing in a suite of Unity provided stores.
                    var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

                    //Consumable
                    foreach (var item in consumableProducts)
                    {
                        var productId = item.ToString();
                        builder.AddProduct(productId, ProductType.Consumable, new IDs() { { productId, GooglePlay.Name }, { productId, AppleAppStore.Name }, });
                    }

                    foreach (var item in nonConsumableProducts)
                    {
                        var productId = item.ToString();
                        builder.AddProduct(productId, ProductType.NonConsumable, new IDs() { { productId, GooglePlay.Name }, { productId, AppleAppStore.Name }, });
                    }

                    // Kick off the remainder of the set-up with an asynchrounous call, passing the configuration 
                    // and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
                    Debug.Log("[IAP] Initialize IAP");
                    UnityPurchasing.Initialize(this, builder);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }
            else
            {
                InvokeCallbackInitIAP(false);
            }

            //InvokeCallbackInitIAP(false);
        }



        public void SetIsTestIAP(bool value)
        {
            isTestIAP = value;
        }

        public bool IsInitialized()
        {
#if UNITY_IAP
            // Only say we are initialized if both the Purchasing references are set.
            return m_StoreController != null && m_StoreExtensionProvider != null;
#else
            return false;
#endif
        }
        #endregion

        #region Payment actions
        public void Buy(string productID, Action<bool, string> callback)
        {
            try
            {
                eventShowIAPBlocking?.Raise();

                if (m_PurchaseInProgress == true)
                {
                    Debug.Log("Please wait, purchase in progress");
                    return;
                }

                if (m_StoreController == null)
                {
                    Debug.LogError("Purchasing is not initialized");
                    return;
                }

                if (m_StoreController.products.WithID(productID) == null)
                {
                    Debug.LogError("No product has id " + productID);
                    return;
                }
                this.callbackPay = callback;
                this.productId = productID;
                m_PurchaseInProgress = true;
                Debug.Log("[IAP] Purchasing product: " + productId);

                if (isTestIAP)
                {
                    FakeProcessPurchase(productID);
                    eventMakePurchase?.Raise();
                }
                else
                {
                    if (IsInitialized())
                    {
                        Product product = m_StoreController.products.WithID(productId);

                        if (product != null && product.availableToPurchase)
                        {
                            Debug.Log(string.Format("[IAP] Purchasing product asychronously: '{0}'", product.definition.id));

                            m_StoreController.InitiatePurchase(product);
                            eventMakePurchase?.Raise();
                        }
                        else
                        {
                            Debug.Log("[IAP] BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");

                            if (this.callbackPay != null)
                            {
                                this.callbackPay(false, null);
                            }
                            this.callbackPay = null;
                        }
                    }
                    else
                    {
                        // Show warrning iap not initialized
                        Debug.Log("[IAP] BuyProductID FAIL. Not initialized.");
                        if (this.callbackPay != null)
                        {
                            this.callbackPay(false, null);
                        }
                        this.callbackPay = null;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        public void RestorePurchases()
        {
            try
            {
                // If Purchasing has not yet been set up ...
                if (!IsInitialized())
                {
                    // ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
                    Debug.Log("[IAP] RestorePurchases FAIL. Not initialized.");
                    return;
                }

                if (m_IsGooglePlayStoreSelected)
                {
                    m_GooglePlayStoreExtensions.RestoreTransactions(OnTransactionsRestored);
                }
                else if (m_IsAppleStoreSelected)
                {
                    m_AppleExtensions.RestoreTransactions(OnTransactionsRestored);
                }
                else
                {
                    Debug.LogError("[IAP] RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private void OnTransactionsRestored(bool success)
        {
            Debug.Log("Transactions restored." + success);
            RestoreItem();
        }

        private void InvokeCallbackInitIAP(bool result)
        {
            this.callbackInit?.Invoke(result);
            this.callbackInit = null;
        }

        #endregion

        #region Payment event listener
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {

            // Purchasing has succeeded initializing. Collect our Purchasing references.
            Debug.Log("[IAP] OnInitialized: PASS");

            // Overall Purchasing system, configured with products for this application.
            m_StoreController = controller;
            // Store specific subsystem, for accessing device-specific store features.
            m_StoreExtensionProvider = extensions;

            m_AppleExtensions = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
            m_TransactionHistoryExtensions = m_StoreExtensionProvider.GetExtension<ITransactionHistoryExtensions>();
            m_GooglePlayStoreExtensions = m_StoreExtensionProvider.GetExtension<IGooglePlayStoreExtensions>();

            foreach (var item in controller.products.all)
            {
                try
                {
                    if (item.availableToPurchase)
                    {
                        //Log.Info (item.metadata.localizedPriceString);
                        localPricesString[item.definition.id] = item.metadata.localizedPriceString;
                        localPrice[item.definition.id] = item.metadata.localizedPrice;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                }
            }

            InvokeCallbackInitIAP(true);
            LogProductDefinitions();
            isWaitForInit = false;

        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
            Debug.Log("[IAP] Billing failed to initialize!");
            switch (error)
            {
                case InitializationFailureReason.AppNotKnown:
                    Debug.LogError("[Buy] Is your App correctly uploaded on the relevant publisher console?");
                    break;

                case InitializationFailureReason.PurchasingUnavailable:
                    // Ask the user if billing is disabled in device settings.
                    Debug.Log("[Buy] Billing disabled!");
                    break;

                case InitializationFailureReason.NoProductsAvailable:
                    // Developer configuration error; check product metadata.
                    Debug.Log("[Buy] No products available for purchase!");
                    break;
            }
            InvokeCallbackInitIAP(false);
            isWaitForInit = false;

        }
        public List<Product> waitProducts =  new List<Product>();
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            // Presume valid for platforms with no R.V.
            bool validPurchase = true;
            m_PurchaseInProgress = false;

            waitProducts.Add(args.purchasedProduct);
            eventHideIAPBlocking?.Raise();


#if (UNITY_ANDROID || UNITY_IOS) && RECEIPT_VALIDATION
            bool isSandboxPurchase = false;
            try
            {
                // Prepare the validator with the secrets we prepared in the Editor obfuscation window.
                var validator = new CrossPlatformValidator(GooglePlayTangle.Data(),
                AppleTangle.Data(), Application.identifier);

                // On Google Play, result has a single product ID.
                // On Apple stores, receipts contain multiple products.
                var result = validator.Validate(args.purchasedProduct.receipt);
                // For informational purposes, we list the receipt(s)
                Debug.Log("[IAP] Receipt is valid. Contents:");
                foreach (IPurchaseReceipt productReceipt in result)
                {
                    Debug.Log(productReceipt.productID);
                    Debug.Log(productReceipt.purchaseDate.ToShortDateString());
                    Debug.Log(productReceipt.transactionID);

                    if (m_IsGooglePlayStoreSelected)
                    {
                        GooglePlayReceipt google = productReceipt as GooglePlayReceipt;
                        if (null != google)
                        {
                            // This is Google's Order ID.
                            // Note that it is null when testing in the sandbox
                            // because Google's sandbox does not provide Order IDs.
                            Debug.Log(google.transactionID);
                            Debug.Log(google.purchaseState);
                            Debug.Log(google.purchaseToken);
                            isSandboxPurchase = false;
                        }
                        else
                        {
                            isSandboxPurchase = true;
                        }
                    }

                    if (m_IsAppleStoreSelected)
                    {
                        AppleInAppPurchaseReceipt apple = productReceipt as AppleInAppPurchaseReceipt;
                        if (null != apple)
                        {
                            Debug.Log(apple.originalTransactionIdentifier);
                            Debug.Log(apple.subscriptionExpirationDate);
                            Debug.Log(apple.cancellationDate);
                            Debug.Log(apple.quantity);
                            isSandboxPurchase = false;
                        }
                        else
                        {
                            isSandboxPurchase = true;
                        }
                    }
                }
            }
            catch (IAPSecurityException e)
            {
                Debug.LogError("[IAP] Invalid receipt, not unlocking content " + e);
                validPurchase = false;
            }
#endif

            try
            {
                if (validPurchase)
                {
                    // Unlock the appropriate content here.
                    productId = args.purchasedProduct.definition.id;
                    var title = args.purchasedProduct.metadata.localizedTitle;
                    var transactionId = args.purchasedProduct.transactionID;

                    if (callbackPay != null)
                    {
                        callbackPay(true, productId);
                    }
                    else
                    {
                        Debug.Log("[IAP] Restore purchase id: " + productId);
                        productIdRestore.Add(productId);

                        return PurchaseProcessingResult.Pending;

                    }

                    Debug.Log(string.Format("[IAP] ProcessPurchase: PASS. Product: '{0}'", productId));
                    callbackPay = null;
                    //FourWeeksTracking.Instance.appsflyer.Purchase(args.purchasedProduct.transactionID, args.purchasedProduct.definition.storeSpecificId, args.purchasedProduct.metadata.localizedPrice, args.purchasedProduct.metadata.isoCurrencyCode);
                }
                else
                {
                    Debug.Log("[IAP] IAP cheat detected");
                    if (callbackPay != null)
                    {
                        callbackPay(false, null);
                    }
                    callbackPay = null;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return PurchaseProcessingResult.Pending;
            }
            // Return a flag indicating whether this product has completely been received, or if the application needs 
            // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
            // saving purchased products to the cloud, and when that save is delayed. 
            eventHideIAPBlocking?.Raise();
            waitProducts.Remove(args.purchasedProduct);
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            try
            {
                // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
                // this reason with the user to guide their troubleshooting actions.
                Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));

                eventHideIAPBlocking?.Raise();
                NotiPanel.instance.SpawnNotiI2(GameConst.PURCHASE_FAIL);

                if (failureReason == PurchaseFailureReason.DuplicateTransaction)
                {
                    callbackPay(false, product.definition.storeSpecificId);
                }
                // Detailed debugging information
                Debug.Log("Store specific error code: " + m_TransactionHistoryExtensions.GetLastStoreSpecificPurchaseErrorCode());
                if (m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription() != null)
                {
                    Debug.Log("Purchase failure description message: " +
                              m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription().message);
                }

                if (callbackPay != null)
                {
                    callbackPay(false, null);
                }
                callbackPay = null;
                m_PurchaseInProgress = false;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        #endregion

        internal void FakeProcessPurchase(string productId)
        {
            // Unlock the appropriate content here.            

            if (callbackPay != null)
            {
                callbackPay(true, productId);
            }
            else
            {
                Debug.Log("[IAP] Restore purchase id: " + productId);
            }


            Debug.Log(string.Format("[IAP] ProcessPurchase: PASS. Product: '{0}'", productId));
            callbackPay = null;
            m_PurchaseInProgress = false;
            // Return a flag indicating whether this product has completely been received, or if the application needs 
            // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
            // saving purchased products to the cloud, and when that save is delayed. 
            //return PurchaseProcessingResult.Complete;
        }

        private void LogProductDefinitions()
        {
            var products = m_StoreController.products.all;
            foreach (var product in products)
            {
#if UNITY_5_6_OR_NEWER
                Debug.Log(string.Format("id: {0}\nstore-specific id: {1}\ntype: {2}\nenabled: {3}\n", product.definition.id, product.definition.storeSpecificId, product.definition.type.ToString(), product.definition.enabled ? "enabled" : "disabled"));
#else
            Debug.Log(string.Format("id: {0}\nstore-specific id: {1}\ntype: {2}\n", product.definition.id,
                product.definition.storeSpecificId, product.definition.type.ToString()));
#endif
            }
        }

        public string GetPriceStringById(string id)
        {
            //Neu test thi lay gia config tren scriptable
            if (isTestIAP && listIAPItemVariable)
            {
                var iapItem = listIAPItemVariable.Value.items.FirstOrDefault(x => x.IdProduct == id);
                if (iapItem != null)
                {
                    //return $"{iapItem.price}$";
                    decimal realPrice = (decimal)iapItem.price;
                    return $"{realPrice:C}";
                }
                else
                {
                    return "";
                }
            }

            try
            {
                if (id.Length == 0)
                {
                    return "";
                }
                return m_StoreController.products.WithID(id).metadata.localizedPriceString;
                //return isoCurrencyCode + localPrices[id];
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString() + ": " + id);
                return "";
            }
        }

        public float GetDiscountbyId(string id)
        {
            var iapItem = listIAPItemVariable.Value.items.FirstOrDefault(x => x.IdProduct == id);
            if (iapItem != null)
            {
                return iapItem.discount;
            }
            return 0;
        }
        public string GetPriceRealStringById(string id)
        {
            var iapItem = listIAPItemVariable.Value.items.FirstOrDefault(x => x.IdProduct == id);
            if (iapItem == null)
            {
                return "";
            }

            decimal saleFactor = 1 - (decimal)iapItem.discount;

            if (isTestIAP)
            {
                decimal realPrice = (decimal)iapItem.price / saleFactor;
                return $"{realPrice:C}";
            }

            if (m_StoreController == null)
            {
                Debug.LogError("Store controller is not initialized.");
                return "";
            }

            Product product = m_StoreController.products.WithID(id);
            if (product != null && product.metadata != null)
            {
                decimal localizedPrice = product.metadata.localizedPrice;
                decimal realPrice = localizedPrice / saleFactor;
                return $"{realPrice:C}";
            }

            return "";
        }

        public string ChangeNumberInPriceLocal(string idStore, float multiplier, float priceDolar)
        {
            if (!IsInitialized() || m_StoreController?.products == null)
            {
                return "$" + priceDolar.ToString("F2");
            }

            var product = m_StoreController.products.WithID(idStore);
            if (product?.metadata == null)
            {
                return "$" + priceDolar.ToString("F2");
            }
            var localPriceNumber = product.metadata.localizedPrice;
            var localPriceString = product.metadata.localizedPriceString;
            if (string.IsNullOrEmpty(localPriceString))
            {
                return "$" + priceDolar.ToString("F2");
            }

            int indexStart = 0;
            int indexEnd = 0;
            for (int i = 0; i < localPriceString.Length; i++)
            {
                if (Char.IsNumber(localPriceString[i]))
                {
                    indexStart = i;
                    break;
                }
            }

            for (int i = localPriceString.Length - 1; i >= 0; i--)
            {
                if (Char.IsNumber(localPriceString[i]))
                {
                    indexEnd = i;
                    break;
                }
            }

            string price = localPriceString.Substring(indexStart, indexEnd + 1 - indexStart);
            string localPriceStringFormat = localPriceString.Replace(price, "{0}");
            if (localPriceNumber > 2000 || localPriceStringFormat.Contains("¥"))
            {
                //return UtilityGame.Format(localPriceStringFormat, (int)(multiplier * (float)localPriceNumber));
                return string.Format(localPriceStringFormat, (int)(multiplier * (float)localPriceNumber));

            }
            else
            {
                //return UtilityGame.Format(localPriceStringFormat, (multiplier * (float)localPriceNumber).ToString("F2"));
                return string.Format(localPriceStringFormat, (multiplier * (float)localPriceNumber).ToString("F2"));
            }
        }

        public void RestoreItem()
        {
            if (productIdRestore.Contains(ProductId.PackageNoAds))
            {
                //GameManager.Instance.dataCreatePlayer.isRemoveAds = true;
                //GameManager.Instance.SaveDataCreatePlayer();
                GameGlobalManager.isNoAds = false;
            }
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            throw new NotImplementedException();
        }

        public bool IsMeetRequired(string idIap)
        {
            // Kiểm tra xem sản phẩm có tồn tại không
            return (consumableProducts.Contains(idIap) || nonConsumableProducts.Contains(idIap));
        }

        public bool IsPermanentCannotPurchase(string idIap)
        {
            return !IsMeetRequired(idIap);
        }

        public void CancelWaitResponse(string idIap, IapRequirement requirement)
        {
            // Hủy yêu cầu đang chờ phản hồi cho sản phẩm cụ thể
        }

        private List<IReward> GetRewardFromID(string idProduct)
        {
            List<IReward> iRewards = new();
            IAPItem iapItem = listIAPItemVariable.Value.items.FirstOrDefault(x => x.IdProduct == idProduct);
            int multi = 1;
            bool isDoubleFirstTime = iapItem.isFirstTimeDouble;

            if(isDoubleFirstTime)
            {
                string packID = iapItem.packID;
                if(!GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.CheckPurchasedById(packID))
                {
                    multi = 2;//lan dau mua 
                }
            }    
            string rewardString = iapItem.rewards;
            string[] rewardPair = rewardString.Split('|');
            foreach (string pair in rewardPair)
            {
                string[] rewardDetail = pair.Split(';');
                BaseItem item = itemNameConfig.GetItemFromName(rewardDetail[0]);
                int quantity = int.Parse(rewardDetail[1]) *multi;

                if (item is ItemPackage itemPackage)
                {
                    PackageReward packageReward = new PackageReward();
                    packageReward.item = itemPackage;
                    packageReward.amount = quantity;
                    packageReward.extractByAmount = true;

                    iRewards.Add(packageReward);

                }
                else
                {
                    ItemInventoryReward inventoryReward = new ItemInventoryReward();
                    inventoryReward.item = item;
                    inventoryReward.amount = quantity;

                    iRewards.Add(inventoryReward);
                }
            }
            return iRewards;
        }

        private List<IReward> RewardExtractFromId(string idProduct)
        {
            List<IReward> iRewards = GetRewardFromID(idProduct);
            List<IReward> result = new();
            foreach (IReward reward in iRewards)
            {
                if (reward is PackageReward packageReward)
                {
                    result.AddRange(packageReward.ExtractRewards());
                }
                else if (reward is ListReward listReward)
                {
                    foreach (var r in listReward.rewards)
                    {
                        if (r is PackageReward nestedPackageReward)
                        {
                            result.AddRange(nestedPackageReward.ExtractRewards());
                        }
                        else
                        {
                            result.Add(r);
                        }
                    }
                }
                else
                {
                    result.Add(reward);
                }
            }

            return result;
        }

        private void ClaimRewardRestoreByID(string idProduct)
        {
            List<IReward> rewards = RewardExtractFromId(idProduct);

            PopupInfoRewards popupInfo = new PopupInfoRewards
            {
                rewards = rewards,
                canMulti = true,
                saveType = RewardClaimTiming.Immediate
            };
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);
        }

        public void ClaimAllRewardRestore()
        {
            if (m_StoreController == null) return;

            List<string> IDProducts = new();

            foreach (var product in waitProducts)
            {
                if(!product.definition.type.Equals(ProductType.NonConsumable))
                {
                    IDProducts.Add(product.definition.id);
                    m_StoreController.ConfirmPendingPurchase(product);
                    IAPItem iapItem = listIAPItemVariable.Value.items.FirstOrDefault(x => x.IdProduct == product.definition.id);
                    bool isDoubleFirstTime = iapItem.isFirstTimeDouble;
                    if(isDoubleFirstTime)
                    {
                        GameDatabase.Instance.playerDataVariable.Value.GemShopDataSave.AddId(iapItem.packID);
                    }
                    else
                    {
                        GameDatabase.Instance.playerDataVariable.Value.ChapterPackDataSave.AddId(iapItem.packID);
                    }
                    GameDatabase.Instance.playerDataVariable.Raise();
                    MMEventManager.TriggerEvent(new IDProductValue()
                    {
                        productID = product.definition.id
                    });
                }    
            }

            if (IDProducts.Count == 0) return;

            List<IReward> rewards = new();
            foreach(string idProduct in IDProducts)
            {
                rewards.AddRange(RewardExtractFromId(idProduct));
            }

            PopupInfoRewards popupInfo = new PopupInfoRewards
            {
                rewards = rewards,
                canMulti = true,
                saveType = RewardClaimTiming.Immediate
            };
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);
        }
    }
    [System.Serializable]
    public class IAPItem
    {
        public string IdProduct;
        public string key;
        public string rewards;
        public float price;
        public float discount;
        public float priceReal;
        public string typeIAP;
        public string packID;
        public bool isFirstTimeDouble;
    }
    [Serializable]
    public class ListIAPItem
    {

        public List<IAPItem> items = new();

        public IReward GetRewardIndex(int index)
        {
            if (items == null || items.Count <= 0) return null;
            IAPItem iAPItem = items[index];
            ListReward listReward = new ListReward();
            if (iAPItem != null)
            {
                string rewardString = iAPItem.rewards;
                string[] rewardStringList = rewardString.Split('|');

                for (int i = 0; i < rewardStringList.Length; i++)
                {

                }
            }
            if (listReward.rewards.Count == 1) return listReward.rewards[0];
            return listReward;
        }

    }

    [System.Serializable]
    public class IDProductValue
    {
        public string productID;
    }    
}