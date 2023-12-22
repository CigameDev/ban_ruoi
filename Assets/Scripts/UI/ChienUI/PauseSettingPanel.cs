using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using com.ootii.Messages;
using System;

public class PauseSettingPanel : PopupBase
{
    [SerializeField] Button musicButton;
    [SerializeField] Button soundEffectButton;
    [SerializeField] Button vibrationButton;
    [SerializeField] Button dmgOnOffButton;
    [SerializeField] Button animSpeedOnOffButton;

    [SerializeField] Button controlDirectButton;//moveMode =0
    [SerializeField] Button controlTouchButton;//moveMode =1

    [SerializeField] Button englishButton;
    [SerializeField] Button vietnameseButton;

    [SerializeField] Button remuseButton;
    [SerializeField] Button homeButton;

    [SerializeField] Transform parentSelectedAbilitiItem;
    [SerializeField] GameObject itemAbilitiPrefab;

    private int countItem = 0;
    
    private void OnEnable()
    {
        DefaultMain();
        SpawnItemAbility();
    }
    private void Start()
    {
        musicButton.onClick.AddListener(ClickMusicButton);

        soundEffectButton.onClick.AddListener(ClickSoundEffectButton);

        vibrationButton.onClick.AddListener(ClickVibrationButton);

        dmgOnOffButton.onClick.AddListener (ClickDmgOnOffButton);

        animSpeedOnOffButton.onClick.AddListener(ClickAnimSpeedOnOffButton);

        controlDirectButton.onClick.AddListener(ClickControlDirectButton);

        controlTouchButton.onClick.AddListener(ClickControlTouchButton);

        remuseButton.onClick.AddListener(ClickRemuseButton);

        homeButton.onClick.AddListener(ClickHomeButton);

        englishButton.onClick.AddListener(ClickEnglishButton);

        vietnameseButton.onClick.AddListener(ClickVietnameseButton);
    }

    private void OnDestroy()
    {
        musicButton.onClick.RemoveListener(ClickMusicButton);

        soundEffectButton.onClick.RemoveListener(ClickSoundEffectButton);

        vibrationButton.onClick.RemoveListener(ClickVibrationButton);

        dmgOnOffButton.onClick.RemoveListener(ClickDmgOnOffButton);

        animSpeedOnOffButton.onClick.RemoveListener(ClickAnimSpeedOnOffButton);

        controlDirectButton.onClick.RemoveListener(ClickControlDirectButton);

        controlTouchButton.onClick.RemoveListener(ClickControlTouchButton);

        remuseButton.onClick.RemoveListener(ClickRemuseButton);

        homeButton.onClick.RemoveListener(ClickHomeButton);

        englishButton.onClick.RemoveListener(ClickEnglishButton);

        vietnameseButton.onClick.RemoveListener(ClickVietnameseButton);
    }
    private void ClickVietnameseButton()
    {
        I2.Loc.LocalizationManager.CurrentLanguageCode = "vi";
    }

    private void ClickEnglishButton()
    {
        I2.Loc.LocalizationManager.CurrentLanguageCode = "en";
    }

    private void DefaultMain()
    {
        ActiveMusic(DataPlayer.GetHasMusic());
        ActiveSoundEffect(DataPlayer.GetHasSoundEffect());
        ActiveVibration(DataPlayer.GetHasVibration());
        ActiveDmgOnOff(DataPlayer.alldata.hasDmgOnOff);
        ActiveAnimSpeedOnOff(DataPlayer.alldata.hasAnimSpeedOnOff);
        SetVisualMoveMode();
    }    

    private void SpawnItemAbility()
    {
        List<AbilityItem> abilities = Manager.Instance.GetSelectedAbilities();
        if (abilities == null || abilities.Count == countItem) return;
        //for(int i =0; i < abilities.Count; i++) 
        for(int i =countItem; i < abilities.Count; i++) 
        {
            var item = Instantiate(itemAbilitiPrefab, parentSelectedAbilitiItem);
            item.gameObject.SetActive(true);
            Sprite sprite = abilities[i].imageSprite;
            if(sprite != null)
            {
                item.GetComponent<ItemAbility>().SetSpriteIcon(sprite);
            }
        }
        countItem = abilities.Count;
    }    
    private void ClickMusicButton()
    {
        bool isMusic = DataPlayer.GetHasMusic();
        isMusic = !isMusic;
        DataPlayer.SetHasMusic(isMusic);
        ActiveMusic(isMusic);

        MessageDispatcher.SendMessage(EventsMessages.ON_OFF_MUSIC, 0);
    }    

    private void ClickSoundEffectButton()
    {
        bool isSoundEffect = DataPlayer.GetHasSoundEffect();
        isSoundEffect = !isSoundEffect;
        DataPlayer.SetHasSoundEffect(isSoundEffect);
        ActiveSoundEffect(isSoundEffect);

    }    

    private void ClickVibrationButton()
    {
        bool isVibration = DataPlayer.GetHasVibration();
        isVibration = !isVibration;
        DataPlayer.SetHasVibration(isVibration);
        ActiveVibration(isVibration);
    }
    private void ClickDmgOnOffButton()
    {
        //chi lam mat hien thi,chua co chuc nang
        bool isDmgOnOff = DataPlayer.alldata.hasDmgOnOff;
        isDmgOnOff = !isDmgOnOff;
        DataPlayer.SetHasDmgOnOff(isDmgOnOff);
        ActiveDmgOnOff(isDmgOnOff);
    }
    private void ClickAnimSpeedOnOffButton()
    {
        //chi lam mat hien thi chua co chuc nang
        bool isAnimSpeedOnOff = DataPlayer.alldata.hasAnimSpeedOnOff;
        isAnimSpeedOnOff = !isAnimSpeedOnOff;
        DataPlayer.SetHasAnimSpeedOnOff(isAnimSpeedOnOff);
        ActiveAnimSpeedOnOff(isAnimSpeedOnOff);
    }
    private void ClickRemuseButton()
    {
        UIManager.Instance.OnResumeGame();
        Close();
    }    

    private void ClickHomeButton()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        SceneManager.LoadScene("TitleScene");
#else
        SceneManager.LoadScene("HomeScene");
#endif
    }

    private void ClickControlDirectButton()
    {
        //Direct
        int moveMode = 0;
        DataPlayer.SetMoveMode(moveMode);
        SetVisualMoveMode();
    }    

    private void ClickControlTouchButton()
    {
        //Touch
        int moveMode = 1;
        DataPlayer.SetMoveMode(moveMode);
        SetVisualMoveMode();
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

    private void ActiveDmgOnOff(bool isDmgOnOff)
    {
        dmgOnOffButton.transform.GetChild(0).gameObject.SetActive(isDmgOnOff);
        dmgOnOffButton.transform.GetChild(1).gameObject.SetActive(!isDmgOnOff);
    }    

    private void ActiveAnimSpeedOnOff(bool isAnimSpeedOnOff)
    {
        animSpeedOnOffButton.transform.GetChild(0).gameObject.SetActive (isAnimSpeedOnOff);
        animSpeedOnOffButton.transform.GetChild(1).gameObject.SetActive (!isAnimSpeedOnOff);
    }    

    private void SetVisualMoveMode()
    {
        int moveMode = DataPlayer.alldata.moveMode;
        if(moveMode == 0)
        {
            //lam sang direct,mo touch
            controlDirectButton.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
            controlTouchButton.gameObject.GetComponent <CanvasGroup>().alpha = 0.5f;
        }
        else//moveMode =1 
        {
            //lam mo direct ,sang touch
            controlDirectButton.gameObject.GetComponent<CanvasGroup>().alpha = 0.5f;
            controlTouchButton.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
        }    
    }
    protected override void OnCompleteShow()
    {
        Time.timeScale = 0f;
    }
}
