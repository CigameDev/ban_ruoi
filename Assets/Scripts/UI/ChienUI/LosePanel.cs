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
using Game02ToolEditor;
using MoreMountains.Tools;
using SpaceShip.Data;
using Spine.Unity;
using Spine;
using AudioManager;
using SpaceShip.Audio;

public class LosePanel : ViewBase
{
    [SerializeField] GameObject gContinue;
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] GameObject levelContainer;
    
    [SerializeField] PlayerDataVariable playerDataVariable;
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
        SoundManager.FastPlaySound(AudioConstant.LOSE_SFX);
        _saveData = Manager.Instance.saveData;
        MMEventManager.TriggerEvent(new ResultLoseEvent(){
            stage = _saveData.mapId,
            wave = _saveData.waveId
        });
        playerDataVariable.ClearSaveGame();
        //SetLevelText();
        SetWavetext();
        SetChapterText();
        PlayAnimAppear();
        UIManager.Instance.SetPlayerControll(false);

        if(Manager.Instance.saveData.canRevive == false)
        {
            Manager.Instance.saveData.canRevive = true;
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
        Time.timeScale = 1f;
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
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpReward(GameManager.Instance.mapPlay - 1, false);
        fillImageLevel.DOFillAmount(expCur*1f/expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            //continueButton.gameObject.SetActive(true);
            gContinue.SetActive(true);
        });

    }


     
    private void SetWavetext()
    {
        //waveText.text = $"Wave\n{Manager.Instance.saveData.waveId}";
        waveText.text = $"{Manager.Instance.saveData.waveId}";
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

}
