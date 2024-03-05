using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(CanvasGroup))]
public class PopupBase : MonoBehaviour
{
    protected RectTransform popup;
    protected CanvasGroup canvasGroup;
    [SerializeField]protected EntryMode entryMode;
    [SerializeField] protected EntryMode exitMode;
    
    protected Tween twOpen;
    protected Tween twClose;


    protected virtual void Awake()
    {
        popup = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }    
    public virtual void Open()
    {
        if (twOpen != null || twClose != null) return;

        switch (entryMode)
        {
            case EntryMode.NONE:
                gameObject.SetActive(true);
                OnCompleteShow();
                break;
            case EntryMode.SLIDE:
                gameObject.SetActive(true);
                popup.anchoredPosition = new Vector2(-1500f, 0f);
                twOpen = popup.DOAnchorPosX(0f, 0.2f).OnComplete(() =>
                {
                    //popup.DOAnchorPosX(0, 0.1f).OnComplete(() =>
                    //{
                    //    twOpen = null;
                    //    OnCompleteShow();
                    //});
                    twOpen = null;
                    OnCompleteShow();
                });
                break;
            case EntryMode.ZOOM:
                gameObject.SetActive(true);

                popup.transform.localScale = Vector3.zero;

                twOpen = popup.DOScale(Vector3.one * 1.2f, 0.1f).OnComplete(() =>
                {
                    popup.DOScale(Vector3.one, 0.1f).OnComplete(() =>
                    {
                        twOpen = null;
                        OnCompleteShow();
                    });
                });
                break;
            case EntryMode.FADE:
                gameObject.SetActive(true);
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, 0.2f).OnComplete(() =>
                {
                    OnCompleteShow();
                });
                break;
        }
    }

    public virtual void Close()
    {
        if (twOpen != null || twClose != null) return;

        switch (exitMode)
        {
            case EntryMode.NONE:
                gameObject.SetActive(false);
                OnCompleteHide();
                break;
            case EntryMode.SLIDE:
                gameObject.SetActive(true);
                OnCompleteHide();
                break;
            case EntryMode.ZOOM:
                gameObject.SetActive(true);
                twClose = popup.DOScale(Vector3.one * 1.2f, 0.1f).OnComplete(() =>
                {
                    popup.DOScale(Vector3.zero, 0.1f).OnComplete(() =>
                    {
                        gameObject.SetActive(false);
                        OnCompleteHide();
                        twClose = null;
                    });
                });
                break;
            case EntryMode.FADE:
                canvasGroup.DOFade(0f, 0.2f).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    canvasGroup.alpha = 1f;
                    OnCompleteHide();
                });
                break;
        }
    }

    protected virtual void OnCompleteShow()
    {

    }  
    
    protected virtual void OnCompleteHide()
    {

    }

}

public enum EntryMode
{
    NONE,
    SLIDE,
    ZOOM,
    FADE
}
