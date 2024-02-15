using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : ViewBase
{
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] PlayerDataVariable playerDataVariable;

    private bool initialized = false;

    private void OnEnable()
    {
        if(!initialized)
        {
            initialized = true;
            return;
        }    
        playerDataVariable.ClearSaveGame();
        SetLevelText();

    }
    private void Start()
    {
        continueButton.onClick.AddListener(ClickContinueButton);
    }
    private void OnDestroy()
    {
        continueButton.onClick.RemoveListener(ClickContinueButton);

    }
    private void ClickContinueButton()
    {
        SceneManager.LoadScene(GameConst.HOMESCENE);
    }

    private void SetLevelText()
    {
        int value = UIManager.Instance.genEnemy_Left.level + 1;
        levelText.text = string.Empty + value;
        fillImageLevel.fillAmount = value * 1.0f / GameConst.ALL_LEVEL;
    }
   
    public override void OnStartShow()
    {
        //SetLevelText();
        //playerDataVariable.ClearSaveGame();

    }
}
