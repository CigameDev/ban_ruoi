using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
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
        GameServiceManager.Instance.isPlaying = false;
        SceneManager.LoadScene(GameConst.HOMESCENE);
    }

    private void SetLevelText()
    {
        int levelCur = DataManager.Instance.currency.playerLevel;


        levelText.text = $"{levelCur}";
        int expCur = DataManager.Instance.currency.expCurrent;
        int expNeed;
        if (levelCur < GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade.Count)
        {
            expNeed = GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade[levelCur].expNeed;
        }
        else
        {
            expNeed = 5000;
        }
        fillImageLevel.fillAmount = expCur * 1f / expNeed;
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpReward(GameManager.Instance.mapPlay - 1, true);
        fillImageLevel.DOFillAmount(expCur * 1f / expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            continueButton.gameObject.SetActive(true);
        });
    }
   
    public override void OnStartShow()
    {
        //SetLevelText();
        //playerDataVariable.ClearSaveGame();
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameWin);
    }
}
