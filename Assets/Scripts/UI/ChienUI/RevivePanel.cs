using com.ootii.Messages;
using DG.Tweening;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RevivePanel : ViewBase
{
    [SerializeField] private Button adsBtn;
    [SerializeField] private Button gemBtn;
    [SerializeField] private Button skipBtn;
    [SerializeField] private PlayerDataVariable playerDataVariable;
    [SerializeField] TextMeshProUGUI timeCount;
    [SerializeField] TextMeshProUGUI gemText;
    [SerializeField] Image fillImage;
    [SerializeField] TMP_FontAsset blackFont, yellowFont;

    private int gemValue = 0;
    private bool initialized = false;
    private DataCurrency currency;
    private Coroutine _ieCooldown;
    protected override void Awake()
    {
        base.Awake();
        currency = DataManager.Instance.currency;
        gemValue = currency.gem;
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            initialized = true;
            return;
        }
        Time.timeScale = 1f;
        fillImage.fillAmount = 1f;
        _ieCooldown = StartCoroutine(IECoolDown());
        gemValue = currency.gem;
        gemText.text = gemValue.ToString();
        timeCount.font = blackFont;

        playerDataVariable.Value.saveLevelData.isRevivePopup = true;
        playerDataVariable.Raise();
    }

    private void Start()
    {
        adsBtn.onClick.AddListener(ClickAdsBtn);
        gemBtn.onClick.AddListener(ClickGemBtn);
        skipBtn.onClick.AddListener(ClickSkipBtn);
    }

    private void OnDestroy()
    {
        adsBtn.onClick.RemoveListener(ClickAdsBtn);
        gemBtn.onClick.RemoveListener(ClickGemBtn);
        skipBtn.onClick.RemoveListener(ClickSkipBtn);
    }

    private void ClickSkipBtn()
    {
        this.gameObject.SetActive(false);
        UIManager.Instance.ShowGameOverPanel();
    }

    private void ClickGemBtn()
    {
        if (gemValue >= 30)
        {
            gemValue -= 30;
            gemText.text = gemValue.ToString();
            ReceiReward();
        }
        else
        {
            string content = I2.Loc.LocalizationManager.GetTranslation("UI/NOT_ENOUGH_GEM");
            NotiPanel.instance.SpawnNoti(content);
        }
    }

    private void ClickAdsBtn()
    {
        if (_ieCooldown != null)
        {
            StopCoroutine(_ieCooldown);
        }
        GameGlobalManager.ShowRewardAdsProxy("revive", () => { ReceiReward(); }, null, ClickSkipBtn);
    }

    private void ReceiReward()
    {
        PlaneController.Instance.gameObject.SetActive(true);
        PlaneController.Instance.OnRevive();
        Manager.Instance.saveData.canRevive = false;
        Manager.Instance.saveData.isRevivePopup = false;
        //playerDataVariable.Value.saveLevelData.canRevive = false;
        //playerDataVariable.Value.saveLevelData.isRevivePopup = false;
        //playerDataVariable.Raise();
        HidePopup();
    }
    private void RewardNoReady()
    {
        string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/RewardAds_NoReady");
        NotiPanel.instance.SpawnNoti(content);
    }
    private IEnumerator IECoolDown()
    {
        int count = 10;
        fillImage.DOFillAmount(0, count).SetEase(Ease.Linear);
        skipBtn.gameObject.SetActive(false);
        timeCount.text = count.ToString();

        while (count > 7)
        {
            yield return new WaitForSeconds(1f);
            count--;
            timeCount.text = count.ToString();
        }

        skipBtn.gameObject.SetActive(true);

        while (count > 0)
        {
            if (count == 5)
            {
                timeCount.font = yellowFont;
            }    
            yield return new WaitForSeconds(1f);
            count--;
            timeCount.text = count.ToString();
        }

        ClickSkipBtn();
    }

    
}