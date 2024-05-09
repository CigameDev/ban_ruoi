using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    [SerializeField] Button sfxBtn, bgmBtn, vibrationBtn;
    [SerializeField] Button controlDirectButton, controlTouchButton;
    [SerializeField] Button languageButton,closeButton;

    [SerializeField] GameObject languagePanel;

    private bool isMusic;
    private bool isSoundEffect;
    private bool isVibration;

    CanvasGroup controlDirectCanvasGroup;
    CanvasGroup controlTouchCanvasGroup;
    private void Awake()
    {
        isMusic = DataPlayer.alldata.hasMusic;
        isSoundEffect = DataPlayer.alldata.hasSoundEffect;
        isVibration = DataPlayer.alldata.hasVibration;

        controlDirectCanvasGroup = controlDirectButton.GetComponent<CanvasGroup>();
        controlTouchCanvasGroup = controlTouchButton.GetComponent<CanvasGroup>();
    }
    private void OnEnable()
    {
        DefaultMain();
    }
    private void Start()
    {
        languageButton.onClick.AddListener(OnClickLanguageBtn);
        closeButton.onClick.AddListener(OnClickCloseBtn);

        controlDirectButton.onClick.AddListener(ClickControlDirectButton);

        controlTouchButton.onClick.AddListener(ClickControlTouchButton);
    }
    private void DefaultMain()
    {
        //ActiveMusic(isMusic);
        //ActiveSoundEffect(isSoundEffect);
        //ActiveVibration(isVibration);
        SetVisualMoveMode();
    }
    private void OnClickCloseBtn()
    {
        this.gameObject.SetActive(false);
    }

    private void OnClickLanguageBtn()
    {
        languagePanel.SetActive(true);
    }

    private void ClickControlDirectButton()
    {
        //Direct
        int moveMode = 0;
        DataPlayer.alldata.moveMode = moveMode;
        DataPlayer.SaveData();
        SetVisualMoveMode();
    }

    private void ClickControlTouchButton()
    {
        //Touch
        int moveMode = 1;
        DataPlayer.alldata.moveMode = moveMode;
        DataPlayer.SaveData();
        SetVisualMoveMode();
    }
    private void SetVisualMoveMode()
    {
        int moveMode = DataPlayer.alldata.moveMode;
        if (moveMode == 0)
        {
            //lam sang direct,mo touch

            controlDirectCanvasGroup.alpha = 1f;
            controlTouchCanvasGroup.alpha = 0.5f;
        }
        else//moveMode =1 
        {
            //lam mo direct ,sang touch

            controlDirectCanvasGroup.alpha = 0.5f;
            controlTouchCanvasGroup.alpha = 1f;
        }
    }
    private void OnDestroy()
    {
        languageButton.onClick.RemoveListener(OnClickLanguageBtn);
        closeButton.onClick.RemoveListener(OnClickCloseBtn);
        controlDirectButton.onClick.RemoveListener(ClickControlDirectButton);
        controlTouchButton.onClick.RemoveListener(ClickControlTouchButton);
    }
}
