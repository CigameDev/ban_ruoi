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

    [SerializeField] List<GameObject> atkItemGameObjects;
    [SerializeField] List<GameObject> passiveItemGameObjects;

    List<AttackItem_Pause> attackItem_Pauses = new();
    List<PassiveItem_Pause> passiveItem_Pauses = new();

    CanvasGroup controlDirectCanvasGroup;
    CanvasGroup controlTouchCanvasGroup;
    CanvasGroup englishCanvasGroup;
    CanvasGroup vietnameCanvasGroup;

    private int countItem = 0;
    private bool initialized = false;
    private bool isMusic;
    private bool isSoundEffect;
    private bool isVibration;
    private bool isAnimSpeedOnOff;

    protected override void Awake()
    {
        base.Awake();
        controlDirectCanvasGroup = controlDirectButton.GetComponent<CanvasGroup>();
        controlTouchCanvasGroup = controlTouchButton.GetComponent<CanvasGroup> ();
        englishCanvasGroup = englishButton.GetComponent<CanvasGroup>();
        vietnameCanvasGroup = vietnameseButton.GetComponent<CanvasGroup>();

        isMusic = DataManager.Instance.settting.hasMusic;
        isSoundEffect = DataManager.Instance.settting.hasSoundEffect;
        isVibration = DataManager.Instance.settting.hasVibration;
        isAnimSpeedOnOff = DataManager.Instance.settting.hasAnimSpeedOnOff;

        GetAbilityItemPause();
    }

    private void GetAbilityItemPause()
    {
        for(int i =0;i< atkItemGameObjects.Count;i++)
        {
            AttackItem_Pause atk = atkItemGameObjects[i].GetComponent<AttackItem_Pause>();
            if( atk != null )
            {
                attackItem_Pauses.Add(atk );
            }    
        }    

        for(int i =0;i< passiveItemGameObjects.Count;i++)
        {
            PassiveItem_Pause pass = passiveItemGameObjects[i].GetComponent<PassiveItem_Pause>();
            if (pass != null)
            {
                passiveItem_Pauses.Add(pass);
            }
        }    
    }

    private void OnEnable()
    {
        if (!initialized)
        {
            initialized = true;
            return;
        }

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

        //if(!initialized)
        //{
        //    initialized = true;
        //}  
        //else
        //{
        //    Time.timeScale = 0f;
        //}
        Time.timeScale = 0f;
        if (PlaneController.Instance != null)
        {
            PlaneController.Instance.SetControllPlayer(false);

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
        ActiveDmgOnOff(DataPlayer.alldata.hasDmgOnOff);
        ActiveAnimSpeedOnOff(isAnimSpeedOnOff);
        SetVisualMoveMode();
    }    

    private void SpawnItemAbility()
    {
        if (Manager.Instance == null) return;
        List<AbilityItem> listAtkItem = Manager.Instance.ShooterAbiOwned.ToList();
        List<AbilityItem> listPassiveItem = Manager.Instance.PassiveAbiOwned.ToList();

        for(int i =0;i< listAtkItem.Count;i++)
        {
            atkItemGameObjects[i].SetActive(true);
            attackItem_Pauses[i].Show(listAtkItem[i]);
        }    
        for(int i =0;i< listPassiveItem.Count;i++)
        {
            passiveItemGameObjects[i].SetActive(true);
            passiveItem_Pauses[i].Show(listPassiveItem[i]);
        }    
    }
    private void ClickMusicButton()
    {
        isMusic = !isMusic;
        DataManager.Instance.settting.hasMusic = isMusic;
        DataManager.Instance.SaveData();
        ActiveMusic(isMusic);

        MessageDispatcher.SendMessage(EventsMessages.ON_OFF_MUSIC, 0);
    }    

    private void ClickSoundEffectButton()
    {
        isSoundEffect = !isSoundEffect;
        DataManager.Instance.settting.hasSoundEffect = isSoundEffect;
        DataManager.Instance.SaveData();
        ActiveSoundEffect(isSoundEffect);

    }    

    private void ClickVibrationButton()
    {
        isVibration = !isVibration;
        DataManager.Instance.settting.hasVibration = isVibration;
        DataManager.Instance.SaveData();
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
        isAnimSpeedOnOff = !isAnimSpeedOnOff;
        DataManager.Instance.settting.hasAnimSpeedOnOff = isAnimSpeedOnOff;
        DataManager.Instance.SaveData();
        ActiveAnimSpeedOnOff(isAnimSpeedOnOff);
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
        DataManager.Instance.settting.moveMode = moveMode;
        DataManager.Instance.SaveData();
        SetVisualMoveMode();
    }    

    private void ClickControlTouchButton()
    {
        //Touch
        int moveMode = 1;
        DataManager.Instance.settting.moveMode = moveMode;
        DataManager.Instance.SaveData();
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
        int moveMode = DataManager.Instance.settting.moveMode;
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
    }

    public override void OnCompleteHide()
    {
        //UIManager.Instance.OnResumeGame();
        GameDatabase.Instance.gameStateVariable.SetPause(false);
    }

    private void OnDisable()
    {
        UIManager.Instance.OnResumeGame();
        GameDatabase.Instance.gameStateVariable.SetPause(false);
    }

}
