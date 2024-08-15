using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System;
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
    [SerializeField] IntVariable energyVariable;
    private Inventory inventory;
    private BaseItem gemItem;
    private BaseItem energyItem;

    private int remainGem;
    private int remainAds;
    private int energyFromGem = 20;
    private int energyFromAd = 5;

    private void Awake()
    {
        inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
        gemItem = GameDatabase.Instance.gemItem;
        energyItem = GameDatabase.Instance.energyItem;

        CheckResetRemainGemAds();
        remainAds = GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainAds;
        remainGem = GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainGem;

        energyFromAd = GameDatabase.Instance.energySO.energyFromAd;
        energyFromGem = GameDatabase.Instance.energySO.energyFromGem;
        energyFromAdText.text = $"x{energyFromAd}";
        energyFromGemText.text = $"x{energyFromGem}";
    }
    private void OnEnable()
    {
        SetTextEnergy();
        SetTextRemainGem();
        SetTextRemainAds();

        if (energyVariable.Value >= GameDatabase.Instance.energySO.maxEnergy)
        {
            coolDownToFull.text = "00:00";
        }    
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
        if (energyVariable.Value >= GameDatabase.Instance.energySO.maxEnergy) return;
        coolDownToFull.text = TimeSpan.FromSeconds(HomeView.Instance.timeToNextEnergy).ToString("mm\\:ss");
    }

    private void ClickGemBtn()
    {
        if (remainGem <= 0) return;
        if (inventory.GetQuantity(gemItem) >= 100)
        {
            GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.BUY_ENERGY_GEM;
            inventory.RemoveItem(gemItem, 100);
            GameDatabase.instance.playerDataVariable.AddEnergy(energyFromGem);
            ReduceRemainGem();
            CheckDisableGemBtn();
            if (inventory.GetQuantity(energyItem) >= GameDatabase.Instance.energySO.maxEnergy)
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
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.BUY_ENERGY_ADS;
        GameDatabase.instance.playerDataVariable.AddEnergy(energyFromAd);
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
        GameDatabase.instance.playerDataVariable.Value.SaveInfoEnergy.remainAds = remainAds;
        GameDatabase.instance.playerDataVariable.Raise();
        SetTextRemainAds();
    }
    private void ReduceRemainGem()
    {
        remainGem--;
        GameDatabase.instance.playerDataVariable.Value.SaveInfoEnergy.remainGem = remainGem;
        GameDatabase.instance.playerDataVariable.Raise();
        SetTextRemainGem();
    }


    private void CheckResetRemainGemAds()
    {
        if (!GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.IsResetRemain()) return;
        GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainGem = GameDatabase.Instance.energySO.maxRemainGemEnergy;
        GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainAds = GameDatabase.Instance.energySO.maxRemainAdsEnergy;
        GameDatabase.Instance.playerDataVariable?.Raise();
    }
    private void OnDestroy()
    {
        gemBtn.onClick.RemoveListener(ClickGemBtn);
        adsBtn.onClick.RemoveListener(ClickAdsBtn);
        closeBtn.onClick.RemoveListener(ClickCloseBtn);
        closeBtn2.onClick.RemoveListener(ClickCloseBtn);
    }


}
