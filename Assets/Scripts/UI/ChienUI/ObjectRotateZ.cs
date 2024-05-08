using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectRotateZ : MonoBehaviour
{
    private Tween tween;
    private RectTransform rect;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        rect.localEulerAngles = Vector3.zero; // Đặt góc xoay ban đầu là 0 độ
        tween = rect.DORotate(new Vector3(0, 0, rect.eulerAngles.z + 360f), 15f, RotateMode.FastBeyond360).SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }

    private void OnDisable()
    {
        tween.Kill();
        rect.localEulerAngles = Vector3.zero;
    }
}
