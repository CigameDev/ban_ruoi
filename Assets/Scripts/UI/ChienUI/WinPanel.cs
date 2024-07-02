using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using EazyEngine.UI;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using Spine;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPanel : UIElement
{
    [SerializeField] GameObject gContinue;
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] PlayerDataVariable playerDataVariable;
    [SerializeField] GameObject levelContainer;
    [SerializeField] DataRewardConfigMap rewardConfigMap;

    [SpineAnimation] public string appear;
    [SpineAnimation] public string idle;
    private SkeletonGraphic skeAnim;
    private Spine.AnimationState skeState;
    private SaveLevelData _saveData;

    private BaseItem goldItem;
    private BaseItem expItem;
    private BaseItem[] equipmentMaterials;
    private Inventory inventory;

    public GameObject prefabIcon;
    public Inventory inventoryIngame;

    private void Awake()
    {
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;
        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
        goldItem = GameDatabase.Instance.goldItem;
        expItem = GameDatabase.Instance.expItem;
        equipmentMaterials = GameDatabase.Instance.equipmentMaterials;

    }
    private void OnEnable()
    {
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameWin);

        SetChapterText();
        _saveData = Manager.Instance.saveData;
        MMEventManager.TriggerEvent(new ResultWinEvent()
        {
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

        if (DataPlayer.alldata.firstWin == false)
        {
            DataPlayer.alldata.firstWin = true;
            DataPlayer.SaveData();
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

    private void ClaimGoldReward()
    {
        int quantity = GetGoldRewardWin();
        inventory.AddItem(goldItem, quantity);
    }

    private void ClaimExpReward()
    {
        //ItemInventoryReward expReward = new ItemInventoryReward();
        //expReward.item = expItem;
        //expReward.amount = GetExpReward();
        //expReward.ClaimReward();

        int amountGoldWin = GetExpRewardWin();
        int amountGoldDrop = (int)Manager.Instance.saveData.pickedGold;
        inventory.AddItem(expItem, amountGoldWin + amountGoldDrop);
    }

    private void ClaimEquimatReward()
    {
        List<int> mats = GetFragmentRewardWin();
        for (int i = 0; i < equipmentMaterials.Length; i++)
        {
            int quantity = mats[i];
            inventory.AddItem(equipmentMaterials[i], quantity);
        }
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
        expCur += GetExpRewardWin();
        fillImageLevel.DOFillAmount(expCur * 1f / expNeed, 2f).SetEase(Ease.Linear).OnComplete(() =>
        {
            DataManager.Instance.currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            //continueButton.gameObject.SetActive(true);
            gContinue.SetActive(true);
        });
    }

    public int GetGoldRewardWin()
    {
        int result = 0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            result += rewardConfigMap.RandomGoldPerWave(indexMap, true);
        }
        return result;
    }
    public List<int> GetFragmentRewardWin()
    {
        int indexMap = GameManager.Instance.mapPlay - 1;
        int countMat = equipmentMaterials.Length;
        List<int> result = Enumerable.Repeat(0, countMat).ToList();
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            int r = UnityEngine.Random.Range(0, countMat);
            result[r] += rewardConfigMap.RandomFragmentPerWave(indexMap, true);
        }
        return result;
    }
    public int GetExpRewardWin()
    {
        int result = 0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            result += rewardConfigMap.GetExpRewardPerWave(indexMap,true);
        }
        return result;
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
        chapterText.text = $"Chapter {GameManager.Instance.mapPlay}";
    }

    public void AddSlotInventory()
    {
        //if(Get)
    }    
    private void ShowReward()
    {
        
    }    
}
