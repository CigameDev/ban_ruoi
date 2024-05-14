using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : PopupBase
{
    public BoolVariable musicVar;
    public BoolVariable sfxVar;
    public BoolVariable vibrationVar;
    [SerializeField] Button soundEffectButton, musicButton, vibrationButton;
    [SerializeField] Button controlDirectButton, controlTouchButton;
    [SerializeField] Button languageButton,closeButton;

    [SerializeField] GameObject languagePanel;

    private bool isMusic;
    private bool isSoundEffect;
    private bool isVibration;

    CanvasGroup controlDirectCanvasGroup;
    CanvasGroup controlTouchCanvasGroup;
    protected override void Awake()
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

        musicButton.onClick.AddListener(ClickMusicButton);

        soundEffectButton.onClick.AddListener(ClickSoundEffectButton);

        vibrationButton.onClick.AddListener(ClickVibrationButton);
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
        //this.gameObject.SetActive(false);
        Close();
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
            controlTouchCanvasGroup.alpha = 0.3f;
        }
        else//moveMode =1 
        {
            //lam mo direct ,sang touch

            controlDirectCanvasGroup.alpha = 0.3f;
            controlTouchCanvasGroup.alpha = 1f;
        }
    }
    private void ActiveMusic(bool isMusic)
    {
        musicButton.transform.GetChild(0).gameObject.SetActive(isMusic);
        musicButton.transform.GetChild(1).gameObject.SetActive(!isMusic);
    }
    private void ActiveSoundEffect(bool isSoundEffect)
    {
        soundEffectButton.transform.GetChild(0).gameObject.SetActive(isSoundEffect);
        soundEffectButton.transform.GetChild(1).gameObject.SetActive(!isSoundEffect);
    }
    private void ActiveVibration(bool isVibration)
    {
        vibrationButton.transform.GetChild(0).gameObject.SetActive(isVibration);
        vibrationButton.transform.GetChild(1).gameObject.SetActive(!isVibration);
    }
    private void ClickMusicButton()
    {
        isMusic = !isMusic;
        DataPlayer.alldata.hasMusic = isMusic;
        DataPlayer.SaveData();
        musicVar.Value = isMusic;
        ActiveMusic(isMusic);

        MessageDispatcher.SendMessage(EventsMessages.ON_OFF_MUSIC, 0);
    }

    private void ClickSoundEffectButton()
    {
        isSoundEffect = !isSoundEffect;
        DataPlayer.alldata.hasSoundEffect = isSoundEffect;
        DataPlayer.SaveData();
        sfxVar.Value = isSoundEffect;
        ActiveSoundEffect(isSoundEffect);

    }

    private void ClickVibrationButton()
    {
        isVibration = !isVibration;
        DataPlayer.alldata.hasVibration = isVibration;
        DataPlayer.SaveData();
        vibrationVar.Value = isVibration;
        ActiveVibration(isVibration);
    }
    private void OnDestroy()
    {
        languageButton.onClick.RemoveListener(OnClickLanguageBtn);
        closeButton.onClick.RemoveListener(OnClickCloseBtn);
        controlDirectButton.onClick.RemoveListener(ClickControlDirectButton);
        controlTouchButton.onClick.RemoveListener(ClickControlTouchButton);
    }
}
