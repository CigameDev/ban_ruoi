using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingScreen : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void FadeLoadingScreen()
    {
        canvasGroup.DOFade(0, 1f).OnComplete(() =>
        {
            this.gameObject.SetActive(false);
        });
    }    
}
