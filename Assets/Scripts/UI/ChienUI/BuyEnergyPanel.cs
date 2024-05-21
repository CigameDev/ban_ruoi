using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyEnergyPanel : PopupBase
{
    [SerializeField] Button gemBtn, adsBtn, closeBtn;
    [SerializeField] TextMeshProUGUI energyText, coolDownToFull;
    [SerializeField] TextMeshProUGUI remainGemText, remainAdsText;
    [SerializeField] TextMeshProUGUI energyFromAdText, energyFromGemText;
    private DataCurrency currency;

    private int remainGem ;
    private int remainAds ;
    private int energyFromGem = 20;
    private int energyFromAd = 5;
    private float timeReset;

    protected override void Awake()
    {
        currency = DataManager.Instance.currency;
        remainGem = currency.remainGemEnergy;
        remainAds = currency.remainAdsEnergy;

        energyFromAd = HomeView.Instance.energySO.energyFromAd;
        energyFromGem = HomeView.Instance.energySO.energyFromGem;
        energyFromAdText.text = $"x{energyFromAd}";
        energyFromGemText.text = $"x{energyFromGem}";
    }
    private void OnEnable()
    {
        timeReset = HomeView.Instance.GetTimeReset();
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
    }
    private float coolDown = 0f;
    private void Update()
    {
        if (HomeView.Instance.IsRecoverEnergy == false) return;
        
        timeReset -= Time.deltaTime;
        coolDownToFull.text = "("+TimeSpan.FromSeconds(timeReset).ToString("mm\\:ss")+")";

        if (timeReset <= 0)
        {
            timeReset = HomeView.Instance.energySO.recoverTimeEnergy * 60;
            SetTextEnergy();
        }
    }

    private void ClickGemBtn()
    {
        if (HomeView.Instance.gemAmount >= 100)
        {
            HomeView.Instance.gemAmount -= 100;
            HomeView.Instance.AddEnergy(energyFromGem);
            SetTextEnergy();
            ReduceRemainGem();
            CheckDisableAdsBtn();
            if (HomeView.Instance.energyAmount >= HomeView.Instance.energySO.maxEnergy)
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
        GameGlobalManager.ShowRewardAdsProxy("BuyEnergy", () => { RewardAfterWatchAds(); }, RewardNoReady, WatchAdsFail);

    }
    private void RewardAfterWatchAds()
    {
        HomeView.Instance.AddEnergy(energyFromAd);
        DataManager.Instance.SaveData();
        SetTextEnergy();
        ReduceRemainAds();
        CheckDisableAdsBtn();
        if(HomeView.Instance.energyAmount >= HomeView.Instance.energySO.maxEnergy)
        {
            coolDownToFull.text = $"({00}:{00})";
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
        Close();
    }

    public void SetTextEnergy()
    {
        energyText.text = $"{HomeView.Instance.energyAmount}";
    }
    private void SetTextRemainGem()
    {
        remainGemText.text = $"Remaining:{remainGem}";
    }
    private void SetTextRemainAds()
    {
        remainAdsText.text = $"Remaining:{remainAds}";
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
    }


}
