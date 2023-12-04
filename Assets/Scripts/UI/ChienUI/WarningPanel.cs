using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningPanel : MonoBehaviour
{
    [SerializeField] RectTransform rectTextWarning;
    [SerializeField] RectTransform rectBG;
    [SerializeField] RectTransform rect;
    
  
    public void Start()
    {
        MessageDispatcher.AddListener(EventsMessages.WAVE_BOSS_START, OnShowWarningPanel);
    }

    private void OnShowWarningPanel(IMessage rMessage)
    {
        MoveIn();
        UIManager.Instance.ShakeScreen(0.05f, 3f);
    }

    
    private void MoveIn()
    {
        rect.DOAnchorPosX(0, 0.5f).SetEase(Ease.InQuad).OnComplete(Move);
    }    

   
    private void Move()
    {
        MoveRectTextWarning();
        MoveRectBGWarning();
    }
    private void MoveRectBGWarning()
    {
        rectBG.DOAnchorPosX(-1500f, 3f).SetEase(Ease.OutQuad);//-1000 3
    }    

    private void MoveRectTextWarning()
    {
        rectTextWarning.DOAnchorPosX(-2000f, 3f).SetEase(Ease.OutQuad).OnComplete(MoveOut);//-1500 3
    }

    private void MoveOut()
    {
        rect.DOAnchorPosX(-2500f, 0.3f).SetEase(Ease.OutQuad).OnComplete(OnHideWarningPanel);
    }

    private void OnHideWarningPanel()
    {
        rect.anchoredPosition = new Vector3(3500f, 0f, 0f);
        rectTextWarning.anchoredPosition = Vector3.zero;
        rectBG.anchoredPosition = Vector3.zero;
    }

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.WAVE_BOSS_START, OnShowWarningPanel);
    }
}
