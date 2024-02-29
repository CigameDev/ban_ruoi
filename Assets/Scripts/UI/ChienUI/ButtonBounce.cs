using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ButtonBounce : MonoBehaviour
{
    private Sequence bounceSequence;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        bounceSequence = DOTween.Sequence();

        bounceSequence.Append(transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.5f).SetEase(Ease.OutQuad));
        bounceSequence.Append(transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.InQuad));
        bounceSequence.SetLoops(-1); // Lặp vô hạn

    }

    private void OnDisable()
    {
        bounceSequence.Kill();
        transform.localScale = Vector3.one;
    }

}
