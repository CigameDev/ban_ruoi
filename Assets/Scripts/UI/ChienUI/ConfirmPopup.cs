using AudioManager;
using EazyEngine.UI;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmPopup : UIElement
{
    [SerializeField] Button continueBtn, nothankBtn_01, nothankBtn_02;

    private void Start()
    {
        continueBtn.onClick.AddListener(OnClickContinueBtn);
        nothankBtn_01.onClick.AddListener(OnClickNothankBtn);
        nothankBtn_02.onClick.AddListener(OnClickNothankBtn);
    }

    private void OnClickNothankBtn()
    {
        Time.timeScale = 1f;
        PlaneController.Instance.gameObject.SetActive(false);
        UIManager.Instance.OnGameOver();
        this.gameObject.SetActive(false);
        //close();
        

    }

    private void OnClickContinueBtn()
    {
        close();
        UIManager.Instance.OnResumeGame();
        GameDatabase.Instance.gameStateVariable.SetPause(false);
        SoundManager.ResumeSounds();
    }
    private void OnDisable()
    {
        
    }
    private void OnDestroy()
    {
        continueBtn.onClick.RemoveListener(OnClickContinueBtn);
        nothankBtn_01.onClick.RemoveListener(OnClickNothankBtn);
        nothankBtn_02.onClick.RemoveListener(OnClickNothankBtn);
    }
}
