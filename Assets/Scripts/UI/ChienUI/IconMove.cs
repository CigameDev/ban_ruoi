using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconMove : MonoBehaviour
{
    public float scaleTo = 0.5f;
    public float scaleDuration = 0.3f;
    public float duration = 0.3f;

    private RectTransform rectTransform;

    public Image icon;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if(icon == null)icon = GetComponent<Image>();
    }
    private void OnEnable()
    {
        rectTransform.localScale = new Vector3(1, 1, 1);
    }

    private IEnumerator CoroutineMove(Vector3 pos,Action action)
    {
        yield return new WaitForSeconds(0.25f);
        rectTransform.DOMove(pos, duration).OnComplete(() => OnCompleteMoveIcon(action));
        rectTransform.DOScale(scaleTo, scaleDuration);

    }
    public void MoveTo(Vector3 pos,Action action)
    {
        StartCoroutine(CoroutineMove(pos, action));
        //rectTransform.DOMove(pos, 0.3f).OnComplete(()=>OnCompleteMoveIcon(action));

    }

    private void OnCompleteMoveIcon(Action action)
    {
        this.gameObject.SetActive(false);
        action?.Invoke();
    }

    public void SetPosition(Vector3 pos)
    {
        rectTransform.position = pos;
    }

    public void SetSpriteIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }

    public void UpdateScaleTo(float value)
    {
        scaleTo = value;
    }
}
