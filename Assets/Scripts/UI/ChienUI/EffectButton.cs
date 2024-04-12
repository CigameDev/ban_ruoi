using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityExtensions;

public class EffectButton : MonoBehaviour
{
    RectTransform rect;
    private float _time = 0.3f;
    [SerializeField] Ease ease = Ease.InOutSine;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }
    public void ZoomInIcon()
    {
        rect.DOScale(1.4f, _time).SetEase(ease);
        rect.DOAnchorPosY(40f, _time).SetEase(ease);

    }
    public void ZoomOutIcon()
    {
        rect.DOScale(1, _time).SetEase(ease);
        rect.DOAnchorPosY(0, _time).SetEase(ease);
    }
}
