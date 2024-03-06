using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlidePopup : PopupBase
{
    public int id = 0;
    public bool moveRight { get; set; }//di chuyen sang ben phai
    public override void Open()
    {
        float anchorPosX = -1500f;
        if(!moveRight)
        {
            anchorPosX = 1500f;
        }    
        gameObject.SetActive(true);
        popup.anchoredPosition = new Vector2(anchorPosX, 0f);
        twOpen = popup.DOAnchorPosX(0f, 0.2f).OnComplete(() =>
        {
            twOpen = null;
            OnCompleteShow();
        });
    }

    public override void Close()
    {
        float anchorPosX = -1500f;
        if(moveRight)
        {
            anchorPosX = 1500f;
        }
        twClose = popup.DOAnchorPosX(anchorPosX, 0.2f).OnComplete(() =>
        {
            gameObject.SetActive(false);
            OnCompleteShow();
            twClose = null;
        });
    }
}
