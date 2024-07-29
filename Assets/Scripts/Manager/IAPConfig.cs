using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPConfig : MonoBehaviour,IStoreListener
{
    public static IAPConfig Instance { get; private set; }

    public ConsumableItem cItem;
    public NonConsumableItem ncItem;
    public SubscriptionItem sItem;

    private IStoreController m_StoreController;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetupBuilder();
    }

    private void SetupBuilder()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(cItem.Id, ProductType.Consumable);
        builder.AddProduct(ncItem.Id, ProductType.NonConsumable);
        builder.AddProduct(sItem.Id, ProductType.Subscription);

        UnityPurchasing.Initialize(this, builder);
    }    

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("Success");
        m_StoreController = controller;
    }

    public void Consumable_Btn_Pressed()
    {
        m_StoreController.InitiatePurchase(cItem.Id);
    }    

    public void NonConsumable_Btn_Pressed()
    {
        // Remove Ads
        m_StoreController.InitiatePurchase(ncItem.Id);
    }    

    public void Subscription_Btn_Pressed()
    {
        m_StoreController.InitiatePurchase(sItem.Id);
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        //Xu ly giao dich thanh cong
        var product = purchaseEvent.purchasedProduct;

        Debug.Log("Purchase Complete " + product.definition.id);

        if(product.definition.id == cItem.Id)
        {

        }    
        else if(product.definition.id == ncItem.Id)
        {

        }    
        else if(product.definition.id == sItem.Id)
        {

        }
        return PurchaseProcessingResult.Complete;
    }
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.Log("Initialize failed" + error);
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.Log("Initialize failed" + error+message);
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.Log("Purchase Fail");
    }

  
}

[Serializable]
public class  ConsumableItem
{
    public string Name;
    public string Id;
    public string desc;
    public float price;
}

[Serializable]
public class NonConsumableItem
{
    public string Name;
    public string Id;
    public string desc;
    public float price;
}

[Serializable]
public class SubscriptionItem
{
    public string Name;
    public string Id;
    public string desc;
    public float price;
    public int timeDuration;
}
