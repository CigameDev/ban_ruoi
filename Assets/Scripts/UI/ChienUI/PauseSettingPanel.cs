using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using com.ootii.Messages;
using System;
using SpaceShip.Core;
using SpaceShip.Data;
using LoogLib.Utils;
using System.Linq;
using AudioManager;
using ScriptableObjectArchitecture;
using UnityEngine.Serialization;

public class PauseSettingPanel : ViewBase
{
    public BoolVariable musicVar;
    public BoolVariable sfxVar;
    public BoolVariable vibrationVar;
    [SerializeField] Button musicButton;
    [SerializeField] Button soundEffectButton;
    [SerializeField] Button vibrationButton;

    [SerializeField] Button controlDirectButton;//moveMode =0
    [SerializeField] Button controlTouchButton;//moveMode =1

    [SerializeField] Button englishButton;
    [SerializeField] Button vietnameseButton;

    [SerializeField] Button remuseButton;
    [SerializeField] Button homeButton;

    [SerializeField] List<AttackItem_Pause> attackItem_Pauses;
    [SerializeField] List<PassiveItem_Pause> passiveItem_Pauses;

    CanvasGroup controlDirectCanvasGroup;
    CanvasGroup controlTouchCanvasGroup;
    CanvasGroup englishCanvasGroup;
    CanvasGroup vietnameCanvasGroup;

    private int countItem = 0;
    private bool initialized = false;
    private bool isMusic;
    private bool isSoundEffect;
    private bool isVibration;

    protected override void Awake()
    {
        base.Awake();
        controlDirectCanvasGroup = controlDirectButton.GetComponent<CanvasGroup>();
        controlTouchCanvasGroup = controlTouchButton.GetComponent<CanvasGroup>();
        englishCanvasGroup = englishButton.GetComponent<CanvasGroup>();
        vietnameCanvasGroup = vietnameseButton.GetComponent<CanvasGroup>();


        isMusic = DataPlayer.alldata.hasMusic;
        isSoundEffect = DataPlayer.alldata.hasSoundEffect;
        isVibration = DataPlayer.alldata.hasVibration;

        GetAbilityItemPause();
    }

    private void GetAbilityItemPause()
    {
        if (attackItem_Pauses == null || attackItem_Pauses.Count != 4)
        {
            attackItem_Pauses = GetComponentsInChildren<AttackItem_Pause>().ToList();
        }

        if (passiveItem_Pauses == null || passiveItem_Pauses.Count != 4)
        {
            passiveItem_Pauses = GetComponentsInChildren<PassiveItem_Pause>().ToList();
        }
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            return;
        }

        DefaultMain();
        SpawnItemAbility();
        if (I2.Loc.LocalizationManager.CurrentLanguageCode == "vi")
        {
            vietnameCanvasGroup.alpha = 1f;
            englishCanvasGroup.alpha = 0.3f;
        }
        else
        {
            vietnameCanvasGroup.alpha = 0.3f;
            englishCanvasGroup.alpha = 1f;
        }

        Time.timeScale = 0f;
        // if (PlaneController.Instance != null)
        // {
        //     PlaneController.Instance.SetControllPlayer(false);
        //
        // }
    }
    private void Start()
    {
        musicButton.onClick.AddListener(ClickMusicButton);

        soundEffectButton.onClick.AddListener(ClickSoundEffectButton);

        vibrationButton.onClick.AddListener(ClickVibrationButton);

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

        controlDirectButton.onClick.RemoveListener(ClickControlDirectButton);

        controlTouchButton.onClick.RemoveListener(ClickControlTouchButton);

        remuseButton.onClick.RemoveListener(ClickRemuseButton);

        homeButton.onClick.RemoveListener(ClickHomeButton);

        englishButton.onClick.RemoveListener(ClickEnglishButton);

        vietnameseButton.onClick.RemoveListener(ClickVietnameseButton);

        GameDatabase.Instance.gameStateVariable.SetPause(false);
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
        ActiveMusic(isMusic);
        ActiveSoundEffect(isSoundEffect);
        ActiveVibration(isVibration);
        SetVisualMoveMode();
    }

    private void SpawnItemAbility()
    {
        if (Manager.Instance == null) return;
        List<AbilityItem> listAtkItem = Manager.Instance.ShooterAbiOwned.ToList();
        List<AbilityItem> listPassiveItem = Manager.Instance.PassiveAbiOwned.ToList();

        for (int i = 0; i < listAtkItem.Count; i++)
        {
            attackItem_Pauses[i].ShowVisual();
            attackItem_Pauses[i].Show(listAtkItem[i]);
        }
        for (int i = 0; i < listPassiveItem.Count; i++)
        {
            passiveItem_Pauses[i].ShowVisual();
            passiveItem_Pauses[i].Show(listPassiveItem[i]);
        }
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
    private void ClickRemuseButton()
    {
        //UIManager.Instance.OnResumeGame();
        HidePopup();
        PlaneController.Instance.SetControllPlayer(true);
    }

    private void ClickHomeButton()
    {
        GameServiceManager.Instance.isPlaying = false;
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
    public override void OnCompleteShow()
    {
        //Time.timeScale = 0f;
        //PlaneController.Instance.SetEnableControll(false);
        GameDatabase.Instance.gameStateVariable.SetPause(true);
        SoundManager.PauseSounds();
    }

    public override void OnCompleteHide()
    {

    }

    private void OnDisable()
    {
        if (!initialized)
        {
            initialized = true;
            return;
        }
        UIManager.Instance.OnResumeGame();
        GameDatabase.Instance.gameStateVariable.SetPause(false);
        SoundManager.ResumeSounds();
    }

}
