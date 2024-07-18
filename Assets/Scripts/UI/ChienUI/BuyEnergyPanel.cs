using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyEnergyPanel : UIElement
{
    [SerializeField] Button gemBtn, adsBtn, closeBtn;
    [SerializeField] Button closeBtn2;
    [SerializeField] TextMeshProUGUI energyText, coolDownToFull;
    [SerializeField] TextMeshProUGUI remainGemText, remainAdsText;
    [SerializeField] TextMeshProUGUI energyFromAdText, energyFromGemText;
    private Inventory inventory;
    private BaseItem gemItem;
    private BaseItem energyItem;
    private DataCurrency currency;

    private int remainGem;
    private int remainAds;
    private int energyFromGem = 20;
    private int energyFromAd = 5;

    private void Awake()
    {
        currency = DataManager.Instance.currency;
        inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
        gemItem = GameDatabase.Instance.gemItem;
        energyItem = GameDatabase.Instance.energyItem;
        remainGem = currency.remainGemEnergy;
        remainAds = currency.remainAdsEnergy;

        energyFromAd = HomeView.Instance.energySO.energyFromAd;
        energyFromGem = HomeView.Instance.energySO.energyFromGem;
        energyFromAdText.text = $"x{energyFromAd}";
        energyFromGemText.text = $"x{energyFromGem}";
    }
    private void OnEnable()
    {
        SetTextEnergy();
        SetTextRemainGem();
        SetTextRemainAds();
    }

    private void Start()
    {
        CheckDisableAdsBtn();
        CheckDisableGemBtn();

        gemBtn.onClick.AddListener(ClickGemBtn);
        adsBtn.onClick.AddListener(ClickAdsBtn);
        closeBtn.onClick.AddListener(ClickCloseBtn);
        closeBtn2.onClick.AddListener(ClickCloseBtn);
    }
    private void Update()
    {
        if (HomeView.Instance.IsRecoverEnergy == false) return;
        coolDownToFull.text = "(" + TimeSpan.FromSeconds(HomeView.Instance.timeToRecoverEnergy).ToString("mm\\:ss") + ")";
    }

    private void ClickGemBtn()
    {
        if (remainGem <= 0) return;
        if (inventory.GetQuantity(gemItem) >= 100)
        {
            inventory.RemoveItem(gemItem, 100);
            GameDatabase.instance.playerDataVariable.AddEnergy(energyFromGem);
            ReduceRemainGem();
            CheckDisableAdsBtn();
            if (inventory.GetQuantity(energyItem) >= HomeView.Instance.energySO.maxEnergy)
            {
                coolDownToFull.text = "(00:00)";
            }
        }
        else
        {
            string content = I2.Loc.LocalizationManager.GetTranslation("UI/NOT_ENOUGH_GEM");
            NotiPanel.instance.SpawnNoti(content);
        }
    }
    private void ClickAdsBtn()
    {
        if (remainAds <= 0) return;
        GameGlobalManager.ShowRewardAdsProxy("BuyEnergy", () => { RewardAfterWatchAds(); }, null, null);
    }
    private void RewardAfterWatchAds()
    {
        HomeView.Instance.AddEnergy(energyFromAd);
        ReduceRemainAds();
        CheckDisableAdsBtn();
        if (inventory.GetQuantity(energyItem) >= HomeView.Instance.energySO.maxEnergy)
        {
            coolDownToFull.text = "(00:00)";
        }

    }
    private void RewardNoReady()
    {
        string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/RewardAds_NoReady");
        NotiPanel.instance.SpawnNoti(content);
    }
    private void WatchAdsFail()
    {

    }
    private void ClickCloseBtn()
    {
        //this.gameObject.SetActive(false);
        close();
    }

    public void SetTextEnergy()
    {
        //energyText.text = $"{HomeView.Instance.energyAmount}";
        energyText.text = $"{inventory.GetQuantity(energyItem)}";
    }
    private void SetTextRemainGem()
    {
        string text = I2.Loc.LocalizationManager.GetTranslation("UI/Remaining");
        remainGemText.text = $"{text}:{remainGem}";
    }
    private void SetTextRemainAds()
    {
        string text = I2.Loc.LocalizationManager.GetTranslation("UI/Remaining");
        remainAdsText.text = $"{text}:{remainAds}";
    }

    private void CheckDisableGemBtn()
    {
        if (remainGem <= 0)
        {
            gemBtn.interactable = false;
        }
    }
    private void CheckDisableAdsBtn()
    {
        if (remainAds <= 0)
        {
            adsBtn.interactable = false;
        }
    }

    private void ReduceRemainAds()
    {
        remainAds--;
        currency.remainAdsEnergy = remainAds;
        DataManager.Instance.SaveData();
        SetTextRemainAds();
    }
    private void ReduceRemainGem()
    {
        remainGem--;
        currency.remainGemEnergy = remainGem;
        DataManager.Instance.SaveData();
        SetTextRemainGem();
    }

    private void OnDestroy()
    {
        gemBtn.onClick.RemoveListener(ClickGemBtn);
        adsBtn.onClick.RemoveListener(ClickAdsBtn);
        closeBtn.onClick.RemoveListener(ClickCloseBtn);
        closeBtn2.onClick.RemoveListener(ClickCloseBtn);
    }


}
