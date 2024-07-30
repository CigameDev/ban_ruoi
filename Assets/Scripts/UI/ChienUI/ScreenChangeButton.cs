using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenChangeButton : MonoBehaviour
{
    [SerializeField] Image bgImage;
    [SerializeField] RectTransform rectIcon;
    [SerializeField] Sprite selectSprite, defaultSprite;
    [SerializeField] GameObject left, right;
    [SerializeField] GameObject text;
    [SerializeField] Ease ease = Ease.InOutSine;
    private float _time = 0.3f;
    private Vector2 smallSize, largeSize;
    private RectTransform rectBg;
    private void Start()
    {
        smallSize = defaultSprite.rect.size;
        largeSize = selectSprite.rect.size;

        rectBg = bgImage.rectTransform;
    }
    public void ZoomInIcon()
    {
        bgImage.sprite = selectSprite;
        rectBg.DOSizeDelta(largeSize,_time).SetEase(ease);
        rectIcon.DOScale(1.6f, _time).SetEase(ease);
        rectIcon.DOAnchorPosY(40f, _time).SetEase(ease);

    }
    public void ZoomOutIcon()
    {
        bgImage.sprite = defaultSprite;
        rectBg.DOSizeDelta(smallSize, _time).SetEase(ease);
        rectIcon.DOScale(1, _time).SetEase(ease);
        rectIcon.DOAnchorPosY(0, _time).SetEase(ease);
    }

    public void ShowLeft(bool isShow)
    {
        left.SetActive(isShow);
    }    

    public void ShowRight(bool isShow)
    {
        right.SetActive(isShow);
    }    

    public void ShowText(bool isShow)
    {
        text.SetActive(isShow);
    }    
}
