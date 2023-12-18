using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] Button restartButton;
    [SerializeField] Button backButton;
    [SerializeField] Button showAdsButton;

    private void Start()
    {
        restartButton.onClick.AddListener(ClickRestartButton);
        restartButton.onClick.AddListener(ClickBackButton);
    }

   

    private void ClickBackButton()
    {

    }

    private void ClickRestartButton()
    {
        UIManager.Instance.RestartBtnPausePanel();
        MessageDispatcher.SendMessage(this,EventsMessages.CHANGE_PRE_HB_BOSS,1f,0f );
        MessageDispatcher.SendMessage(this,EventsMessages.CHANGE_CUR_HB_BOSS, 1f,0f);
        this.gameObject.SetActive(false);
    }
}
