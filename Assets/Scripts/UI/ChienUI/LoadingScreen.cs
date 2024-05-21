using DG.Tweening;
using ScriptableObjectArchitecture;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingScreen : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    [SerializeField] GameEvent eventStartGame;
    private void Awake()
    {
        //canvasGroup = GetComponent<CanvasGroup>();
    }
    public void FadeLoadingScreen()//InSpector
    {
        this.gameObject.SetActive(false);
    }    

    public void RaiseEventStartGame()//Inspector
    {
        eventStartGame?.Raise();
    }
}
