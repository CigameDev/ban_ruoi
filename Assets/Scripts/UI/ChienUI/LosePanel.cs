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
using EazyEngine.UI;
using JetBrains.Annotations;
using System.Linq;

public class LosePanel : UIElement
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
    private SaveLevelData _saveData;

    private BaseItem goldItem;
    private BaseItem expItem;
    private BaseItem[] equipmentMaterials;


    private void Awake()
    {
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;

        goldItem = GameDatabase.Instance.goldItem;
        expItem = GameDatabase.Instance.expItem;
        equipmentMaterials = GameDatabase.Instance.equipmentMaterials;
    }
    private void OnEnable()
    {
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameLose);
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
        ClaimGoldReward();
        ClaimExpReward();
        ClaimEquimatReward();
        GameDatabase.Instance.playerDataVariable.Raise();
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
    private void ClaimGoldReward()
    {
        ItemInventoryReward goldReward = new ItemInventoryReward();
        goldReward.item = goldItem;
        goldReward.amount = GetGoldRewardLose();
        goldReward.ClaimReward();
    }

    private void ClaimExpReward()
    {
        ItemInventoryReward expReward = new ItemInventoryReward();
        expReward.item = expItem;
        expReward.amount = GetExpRewardLose();
        Debug.Log("nhan thuong exp "+expReward.amount);
        expReward.ClaimReward();
    }

    private void ClaimEquimatReward()
    {
        List<int> mats = GetFragmentReward();
        for(int i = 0;i< equipmentMaterials.Length;i++)
        {
            ItemInventoryReward matReward = new ItemInventoryReward();
            matReward.item = equipmentMaterials[i];
            matReward.amount = mats[i];
            matReward.ClaimReward();
        }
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
        //expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.rewardConfigMap.GetExpRewardPerWave(GameManager.Instance.mapPlay - 1, false);
        expCur += Manager.Instance.saveData.waveId * GameDatabase.Instance.GetExpRewardPerWave(GameManager.Instance.mapPlay - 1, false);
        fillImageLevel.DOFillAmount(expCur*1f/expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            //continueButton.gameObject.SetActive(true);
            gContinue.SetActive(true);
        });

    }

    public int GetGoldRewardLose()
    {
        int result =0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i =0;i < Manager.Instance.saveData.waveId;i++)
        {
            result += GameDatabase.Instance.GetGoldRewardPerWave(indexMap, false);
        }    
        return result;
    }    
   

    public List<int>GetFragmentReward()
    {
        int indexMap = GameManager.Instance.mapPlay - 1;
        int countMat = equipmentMaterials.Length;
        List<int>result = Enumerable.Repeat(0,countMat).ToList();
        for(int i =0;i < Manager.Instance.saveData.waveId;i++)
        {
            int r = UnityEngine.Random.Range(0, countMat);
            result[r]+= GameDatabase.Instance.GetFragmentRewardPerWave(indexMap, false);
        }
        return result;
    }
    public int GetExpRewardLose()
    {
        int result = 0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            result += GameDatabase.Instance.GetExpRewardPerWave(indexMap, false);
        }
        return result;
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
