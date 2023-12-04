using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPEnemy : MonoBehaviour
{
    [SerializeField] private Image preHealthImage;
    [SerializeField] private Image curHealthImage;
    [SerializeField] private TextMeshProUGUI nameBoss;

  
    private void OnEnable()
    {
        preHealthImage.fillAmount = 1f;
        curHealthImage.fillAmount = 1f;

    }
    private void Start()
    {
        MessageDispatcher.AddListener(EventsMessages.CHANGE_NAMEBOSS, OnChangeNameBoss, true);
        MessageDispatcher.AddListener(EventsMessages.CHANGE_PRE_HB_BOSS, OnChangePreHBBoss, true);
        MessageDispatcher.AddListener(EventsMessages.CHANGE_CUR_HB_BOSS, OnChangeCurHBBoss, true);
    }

    private void OnChangeNameBoss(IMessage rMessage)
    {
        SetBossName((string)rMessage.Data);
    }

    private void OnChangePreHBBoss(IMessage rMessage)
    {
        SetPreHealthBarBoss((float)rMessage.Data);
    }
    private void SetPreHealthBarBoss(float percentHp)
    {
        ShowPreHealthImage();
        preHealthImage.DOFillAmount(percentHp, 0.1f).SetEase(Ease.OutQuad).OnComplete(HidePreHealthImage);

    }    

    private void OnChangeCurHBBoss(IMessage rMessage)
    {
        SetCurHealthBarBoss((float)rMessage.Data);
    }    
    private void SetCurHealthBarBoss(float percentHp)
    {
        curHealthImage.DOFillAmount(percentHp, 0.1f).SetEase(Ease.OutQuad);

    }

    public void SetBossName(string bossName)
    {
        nameBoss.text = bossName;
    }

    private void ShowPreHealthImage()
    {
        preHealthImage.gameObject.SetActive(true);
    }    

    private void HidePreHealthImage()
    {
        preHealthImage.gameObject.SetActive(false);
    }    

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_NAMEBOSS,OnChangeNameBoss,true);
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_PRE_HB_BOSS, OnChangePreHBBoss, true);
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_CUR_HB_BOSS, OnChangeCurHBBoss, true);
    }

}
