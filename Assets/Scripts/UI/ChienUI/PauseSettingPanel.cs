using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using com.ootii.Messages;
using System;

public class PauseSettingPanel : ViewBase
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

    CanvasGroup controlDirectCanvasGroup;
    CanvasGroup controlTouchCanvasGroup;
    CanvasGroup englishCanvasGroup;
    CanvasGroup vietnameCanvasGroup;

    private int countItem = 0;
    private bool initialized = false;

    protected override void Awake()
    {
        base.Awake();
        controlDirectCanvasGroup = controlDirectButton.GetComponent<CanvasGroup>();
        controlTouchCanvasGroup = controlTouchButton.GetComponent<CanvasGroup> ();
        englishCanvasGroup = englishButton.GetComponent<CanvasGroup>();
        vietnameCanvasGroup = vietnameseButton.GetComponent<CanvasGroup>();

        
    }
    private void OnEnable()
    {
        Debug.Log("Bat Pause Setting");
        DefaultMain();
        SpawnItemAbility();
        if(I2.Loc.LocalizationManager.CurrentLanguageCode == "vi")
        {
            vietnameCanvasGroup.alpha = 1f;
            englishCanvasGroup.alpha = 0.3f;
        }   
        else
        {
            vietnameCanvasGroup.alpha = 0.3f;
            englishCanvasGroup.alpha = 1f;
        }
        //PlaneController.Instance.SetEnableControll(false);

        if(!initialized)
        {
            initialized = true;
        }  
        else
        {
            Time.timeScale = 0f;
        }
        if (PlaneController.Instance != null)
        {
            PlaneController.Instance.SetEnableControll(false);

        }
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
        vietnameCanvasGroup.alpha = 1f;
        englishCanvasGroup.alpha = 0.3f;
    }

    private void ClickEnglishButton()
    {
        I2.Loc.LocalizationManager.CurrentLanguageCode = "en";
        vietnameCanvasGroup.alpha = 0.3f;
        englishCanvasGroup.alpha = 1f;
    }

    private void DefaultMain()
    {
        ActiveMusic(DataPlayer.alldata.hasMusic);
        ActiveSoundEffect(DataPlayer.alldata.hasSoundEffect);
        ActiveVibration(DataPlayer.alldata.hasVibration);
        ActiveDmgOnOff(DataPlayer.alldata.hasDmgOnOff);
        ActiveAnimSpeedOnOff(DataPlayer.alldata.hasAnimSpeedOnOff);
        SetVisualMoveMode();
    }    

    private void SpawnItemAbility()
    {
        if (Manager.Instance == null) return;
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
        bool isMusic = DataPlayer.alldata.hasMusic;
        isMusic = !isMusic;
        DataPlayer.alldata.hasMusic = isMusic;
        ActiveMusic(isMusic);

        MessageDispatcher.SendMessage(EventsMessages.ON_OFF_MUSIC, 0);
    }    

    private void ClickSoundEffectButton()
    {
        bool isSoundEffect = DataPlayer.alldata.hasSoundEffect;
        isSoundEffect = !isSoundEffect;
        DataPlayer.alldata.hasSoundEffect = isSoundEffect;
        ActiveSoundEffect(isSoundEffect);

    }    

    private void ClickVibrationButton()
    {
        bool isVibration = DataPlayer.alldata.hasVibration;
        isVibration = !isVibration;
        DataPlayer.alldata.hasVibration = isVibration;
        ActiveVibration(isVibration);
    }
    private void ClickDmgOnOffButton()
    {
        //chi lam mat hien thi,chua co chuc nang
        bool isDmgOnOff = DataPlayer.alldata.hasDmgOnOff;
        isDmgOnOff = !isDmgOnOff;
        DataPlayer.alldata.hasDmgOnOff = isDmgOnOff;
        ActiveDmgOnOff(isDmgOnOff);
    }
    private void ClickAnimSpeedOnOffButton()
    {
        //chi lam mat hien thi chua co chuc nang
        bool isAnimSpeedOnOff = DataPlayer.alldata.hasAnimSpeedOnOff;
        isAnimSpeedOnOff = !isAnimSpeedOnOff;
        DataPlayer.alldata.hasAnimSpeedOnOff=isAnimSpeedOnOff;
        ActiveAnimSpeedOnOff(isAnimSpeedOnOff);
    }
    private void ClickRemuseButton()
    {
        //UIManager.Instance.OnResumeGame();
        HidePopup();
        PlaneController.Instance.SetEnableControll(true);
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
        DataPlayer.alldata.moveMode = moveMode;
        SetVisualMoveMode();
    }    

    private void ClickControlTouchButton()
    {
        //Touch
        int moveMode = 1;
        DataPlayer.alldata.moveMode = moveMode;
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
    public override void OnCompleteShow()
    {
        //Time.timeScale = 0f;
        //PlaneController.Instance.SetEnableControll(false);

    }

    public override void OnCompleteHide()
    {
        //UIManager.Instance.OnResumeGame();
    }

    private void OnDisable()
    {
        UIManager.Instance.OnResumeGame();
    }

}
