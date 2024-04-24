using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommingSoon : MonoBehaviour
{
    [SerializeField] RectTransform rect;

    private float delayTime = 2f;
    private void OnEnable()
    {
        Invoke(nameof(Hide), delayTime);
    }

    public void Show()
    {

    }    

    public void MoveUp()
    {
        float anchorPosY = rect.anchoredPosition.y;
        rect.DOAnchorPosY(88f, 0.1f);
    }    
    public void Hide()
    {
        this.gameObject.SetActive(false);
    }    
}
