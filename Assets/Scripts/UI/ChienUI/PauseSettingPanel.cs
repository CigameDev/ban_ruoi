using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseSettingPanel : MonoBehaviour
{
    [SerializeField] Button soundButton;
    [SerializeField] Button soundEffectButton;
    [SerializeField] Button vibrationButton;
    [SerializeField] Button dmgOnOffButton;
    [SerializeField] Button animSpeedOnOffButton;

    [SerializeField] Button remuseButton;
    [SerializeField] Button homeButton;

    private void Start()
    {
        soundButton.onClick.AddListener(ClickHomeButton);

        soundEffectButton.onClick.AddListener(ClickSoundEffectButton);

        vibrationButton.onClick.AddListener(ClickVibrationButton);

        dmgOnOffButton.onClick.AddListener (ClickDmgOnOffButton);

        animSpeedOnOffButton.onClick.AddListener(ClickAnimSpeedOnOffButton);

        remuseButton.onClick.AddListener(ClickRemuseButton);

        homeButton.onClick.AddListener(ClickHomeButton);
    }

    private void ClickSoundButton()
    {

    }    

    private void ClickSoundEffectButton()
    {

    }    

    private void ClickVibrationButton()
    {

    }
    private void ClickDmgOnOffButton()
    {

    }
    private void ClickAnimSpeedOnOffButton()
    {

    }
    private void ClickRemuseButton()
    {

    }    

    private void ClickHomeButton()
    {

    }    

}
