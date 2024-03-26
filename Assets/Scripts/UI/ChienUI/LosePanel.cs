using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SpaceShip.Core;
using DG.Tweening;
using SpaceShip.Data;

public class LosePanel : ViewBase
{
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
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
        SetWavetext();
        SetChapterText();
        UIManager.Instance.SetPlayerControll(false);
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
        Time.timeScale = 1f;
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
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpReward(GameManager.Instance.mapPlay - 1, false);
        fillImageLevel.DOFillAmount(expCur*1f/expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            continueButton.gameObject.SetActive(true);
        });

    }


     
    private void SetWavetext()
    {
        waveText.text = $"Wave\n{Manager.Instance.saveData.waveId}";
    }    

    private void SetChapterText()
    {
        //chapterText.text = $"CHAPTER {DataPlayer.alldata.mapCurrent}";
        chapterText.text = $"CHAPTER {GameManager.Instance.mapPlay}";
    }

    public override void OnStartShow()
    {
        base.OnStartShow();
        //playerDataVariable.ClearSaveGame();

        //SetLevelText();
        //SetWavetext();
        //SetChapterText();
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameLose);
    }
   
}
