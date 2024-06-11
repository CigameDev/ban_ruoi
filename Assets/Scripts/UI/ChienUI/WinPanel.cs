using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.UI;
using Spine;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : ViewBase
{
    [SerializeField] GameObject gContinue;
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] PlayerDataVariable playerDataVariable;
    [SerializeField] GameObject levelContainer;

    [SpineAnimation] public string appear;
    [SpineAnimation] public string idle;
    private SkeletonGraphic skeAnim;
    private Spine.AnimationState skeState;
    private bool initialized = false;
    private SaveLevelData _saveData;

    protected override void Awake()
    {
        base.Awake();
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;

    }
    private void OnEnable()
    {
        if(!initialized)
        {
            initialized = true;
            return;
        }
        SetChapterText();
        _saveData = Manager.Instance.saveData;
        MMEventManager.TriggerEvent(new ResultWinEvent(){
            stage = _saveData.mapId,
            wave = _saveData.waveId
        });
        playerDataVariable.ClearSaveGame();
        //SetLevelText();
        PlayAnimAppear();

        if (Manager.Instance.saveData.canRevive == false)
        {
            Manager.Instance.saveData.canRevive = true;
        }

        if(DataPlayer.alldata.firstWin == false)
        {
            DataPlayer.alldata.firstWin = true;
            DataPlayer.SaveData();
        }    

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
        levelContainer.SetActive(true);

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
        Debug.Log(Manager.Instance.saveData.waveId + "hahaha");
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpReward(GameManager.Instance.mapPlay - 1, true);
        fillImageLevel.DOFillAmount(expCur * 1f / expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            //continueButton.gameObject.SetActive(true);
            gContinue.SetActive(true);
        });
    }
   
    public override void OnStartShow()
    {
        //SetLevelText();
        //playerDataVariable.ClearSaveGame();
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameWin);
    }

    public void PlayAnimIdle()
    {
        skeState.ClearTrack(0);
        var trackEntry = skeState.SetAnimation(0, idle, true);
    }    
    private void PlayAnimAppear()
    {
        skeState.ClearTrack(0);
        var trackEntry = skeState.SetAnimation(0, appear, false);
        trackEntry.Complete += Appear_Complete;
    }

    private void Appear_Complete(TrackEntry trackEntry)
    {
        PlayAnimIdle();
        SetLevelText();
    }
    private void SetChapterText()
    {
        //chapterText.text = $"Chapter {DataManager.Instance.map.mapCurrent}";
        chapterText.text = $"Chapter {GameManager.Instance.mapPlay}";
    }    
}
