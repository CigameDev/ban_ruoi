using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconMove : MonoBehaviour
{
    private RectTransform rectTransform;

    private Image icon;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        icon = GetComponent<Image>();
    }
    private void OnEnable()
    {
        rectTransform.localScale = new Vector3(1, 1, 1);
    }

    private IEnumerator CoroutineMove(Vector3 pos,Action action)
    {
        yield return new WaitForSeconds(0.25f);
        rectTransform.DOMove(pos, 0.3f).OnComplete(() => OnCompleteMoveIcon(action));
        rectTransform.DOScale(0.5f, 0.3f);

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
}
