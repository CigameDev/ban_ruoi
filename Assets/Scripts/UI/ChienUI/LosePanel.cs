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
        Time.timeScale = 1f;
        SceneManager.LoadScene(GameConst.HOMESCENE);
    }

    private void SetLevelText()
    {
        int levelCur = GameDatabase.Instance.dataPlayer.Value.playerLevel;

        levelText.text = $"{levelCur}";
        int expCur = GameDatabase.Instance.dataPlayer.Value.expCurrent;
        int expNeed = GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade[levelCur].expNeed;
        fillImageLevel.fillAmount = expCur * 1f / expNeed;
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpReward(GameManager.Instance.mapPlay - 1, false);
        fillImageLevel.DOFillAmount(expCur*1f/expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            GameDatabase.Instance.dataPlayer.Value.expCurrent = expCur;
            GameDatabase.Instance.dataPlayer.Raise();
            continueButton.gameObject.SetActive(true);
        });

    }


     
    private void SetWavetext()
    {
        waveText.text = $"Wave\n{Manager.Instance.saveData.waveId}";
    }    

    private void SetChapterText()
    {
        chapterText.text = $"CHAPTER {DataPlayer.alldata.mapCurrent}";
    }

    public override void OnStartShow()
    {
        base.OnStartShow();
        //playerDataVariable.ClearSaveGame();

        //SetLevelText();
        //SetWavetext();
        //SetChapterText();
    }
   
}
