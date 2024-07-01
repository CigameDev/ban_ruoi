using DG.Tweening;
using ScriptableObjectArchitecture;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingScreen : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    [SerializeField] GameEvent eventStartGame;
    [SerializeField] GameEvent eventLoadingIdle;
    [SerializeField] GameEvent eventCloseLoadingGame;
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

    public void RaiseEventLoadingIdle()//Inspector
    {
        eventLoadingIdle?.Raise();
    }

    public void RaiseEventCloseLoadingGame()//Inspector
    {
        if (GameServiceManager.Instance.isGameplayLoaded) return;
        eventCloseLoadingGame?.Raise();
    }
}
