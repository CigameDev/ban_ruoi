using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RevivePanel : MonoBehaviour
{
    [SerializeField] private Button adsBtn;
    [SerializeField] private Button reviveBtn;
    [SerializeField] private Button skipBtn;
    [SerializeField] TextMeshProUGUI timeCount;

    private void Start()
    {
        adsBtn.onClick.AddListener(ClickAdsBtn);
        reviveBtn.onClick.AddListener(ClickReviveBtn);
        skipBtn.onClick.AddListener(ClickSkipBtn);
    }

    private void OnDestroy()
    {
        adsBtn.onClick.RemoveListener(ClickAdsBtn);
        reviveBtn.onClick.RemoveListener(ClickReviveBtn);
        skipBtn.onClick.RemoveListener(ClickSkipBtn);
    }
    private void ClickSkipBtn()
    {
        this.gameObject.SetActive(false);
        UIManager.Instance.ShowGameOverPanel();
    }

    private void ClickReviveBtn()
    {
        // tru 30 coin ,hoi sinh
        UIManager.Instance.RestartBtnPausePanel();
        MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_PRE_HB_BOSS, 1f, 0f);
        MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_CUR_HB_BOSS, 1f, 0f);
        this.gameObject.SetActive(false);
    }

    private void ClickAdsBtn()
    {
        //xem ads sau do hoi sinh
        UIManager.Instance.RestartBtnPausePanel();
        MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_PRE_HB_BOSS, 1f, 0f);
        MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_CUR_HB_BOSS, 1f, 0f);
        this.gameObject.SetActive(false);
    }
}
