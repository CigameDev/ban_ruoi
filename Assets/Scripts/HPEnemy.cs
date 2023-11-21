using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPEnemy : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI nameBoss;

    private void Awake()
    {
        //MessageDispatcher.AddListener(EventsMessages.CHANGE_NAMEBOSS,OnChangeNameBoss,true);
        //MessageDispatcher.AddListener(EventsMessages.CHANGE_HEALTHBAR_BOSS,OnChangeHealthBarBoss,true);
    }
    private void OnEnable()
    {
        fillImage.fillAmount = 1f;


    }
    private void Start()
    {
        MessageDispatcher.AddListener(EventsMessages.CHANGE_NAMEBOSS, OnChangeNameBoss, true);
        MessageDispatcher.AddListener(EventsMessages.CHANGE_HEALTHBAR_BOSS, OnChangeHealthBarBoss, true);
    }

    private void OnChangeNameBoss(IMessage rMessage)
    {
        SetBossName((string)rMessage.Data);
    }

    private void OnChangeHealthBarBoss(IMessage rMessage)
    {
        SetHealthBarEnemy((float)rMessage.Data);
    }
    private void SetHealthBarEnemy(float percentHp)
    {
        fillImage.fillAmount = percentHp;
    }    

    public void SetBossName(string bossName)
    {
        nameBoss.text = bossName;
    }


    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_NAMEBOSS,OnChangeNameBoss,true);
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_HEALTHBAR_BOSS, OnChangeHealthBarBoss, true);
    }

}
