using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class PlinkUI : MonoBehaviour
{
    private Sequence sequence;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        sequence = DOTween.Sequence();

        sequence.Join(transform.DOScaleX(0.9f, 1f).SetEase(Ease.InOutSine));
        sequence.Join(canvasGroup.DOFade(0.5f, 1f).SetEase(Ease.InOutSine));
        sequence.Append(transform.DOScaleX(1f, 1f).SetEase(Ease.InOutSine));
        sequence.Join(canvasGroup.DOFade(1f, 1f).SetEase(Ease.InOutSine));
        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.Play();

    }

    private void OnDisable()
    {
        sequence.Kill();
        transform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
    }
}
