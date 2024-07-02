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
using SpaceShip.SO_Data;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor.Drawers;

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
    [SerializeReference]
    public List<IReward> rewardDrop;

    private List<IReward> reward = new();
    [SerializeField] GameObject visualItemPrefab;
    [SerializeField] Transform content;

    private void Awake()
    {
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;

        goldItem = GameDatabase.Instance.goldItem;
        expItem = GameDatabase.Instance.expItem;
        equipmentMaterials = GameDatabase.Instance.equipmentMaterials;
        inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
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
        //ClaimGoldReward();
        //ClaimExpReward();
        //ClaimEquimatReward();
        SetReward();
        ClaimReward();
        ShowReward();
        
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
        int amountGoldLose = GetGoldRewardLose();//gold nhan theo cac wave
        int amountGoldDrop = (int)Manager.Instance.saveData.pickedGold;//gold drop bi roi trong gameplay
        inventory.AddItem(goldItem, amountGoldLose +amountGoldDrop);
    }

    private void ClaimExpReward()
    {
        int quantity = GetExpRewardLose();
        inventory.AddItem(expItem, quantity);
    }

    private void ClaimEquimatReward()
    {
        List<int> mats = GetFragmentRewardLose();
        for (int i = 0; i < equipmentMaterials.Length; i++)
        {
            int quantity = mats[i];
            inventory.AddItem(equipmentMaterials[i], quantity);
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
        expCur += GetExpRewardLose();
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
            result += rewardConfigMap.RandomGoldPerWave(indexMap, false);
        }    

        result += (int)Manager.Instance.saveData.pickedGold;
        return result;
    }    
   

    public List<int>GetFragmentRewardLose()
    {
        int indexMap = GameManager.Instance.mapPlay - 1;
        int countMat = equipmentMaterials.Length;
        List<int>result = Enumerable.Repeat(0,countMat).ToList();
        for(int i =0;i < Manager.Instance.saveData.waveId;i++)
        {
            int r = UnityEngine.Random.Range(0, countMat);
            result[r]+= rewardConfigMap.RandomFragmentPerWave(indexMap, false);
        }
        return result;
    }
    public int GetExpRewardLose()
    {
        int result = 0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            result += rewardConfigMap.GetExpRewardPerWave(indexMap, false);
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
    private void SetReward()
    {
        ItemInventoryReward expReward = new ItemInventoryReward()
        {
            item = expItem,
            amount = GetExpRewardLose(),
        };
        reward.Add(expReward);

        ItemInventoryReward goldReward = new ItemInventoryReward()
        {
            item = goldItem,
            amount = GetGoldRewardLose(),
        };
        reward.Add(goldReward);

        List<int> mats = GetFragmentRewardLose();
        for (int i = 0; i < equipmentMaterials.Length; i++)
        {
            if (mats[i]>0)
            {
                ItemInventoryReward fragmentReward = new ItemInventoryReward()
                {
                    item = equipmentMaterials[i],
                    amount = mats[i],
                };
                reward.Add(fragmentReward);
            }    
        }

        for(int i =0;i < rewardDrop.Count;i++)
        {
            reward.Add(rewardDrop[i]);
        }
    }    

    private void ClaimReward()
    {
        for(int i=0;i < reward.Count;i++)
        {
            reward[i].Claim();
        }
    }    
    private List<VisualItem> visualItems = new List<VisualItem>();
    private void ShowReward()
    {
        for(int i =0;i< reward.Count; i++)
        {
            var obj = Instantiate(visualItemPrefab, content);
            obj.SetActive(true);
            VisualItem visualItem = obj.GetComponent<VisualItem>();
            visualItems.Add(visualItem);
            if (reward[i] is ItemInventoryReward _reward)
            {
                visualItem.ShowAmountText(true, _reward.amount);
                Sprite icon = _reward.item.GetIcon(0);
                if(icon != null )
                {
                    visualItem.SetIconItem(icon);
                }
                Sprite bgIcon = _reward.item.GetIcon(1);
                if(bgIcon != null )
                {
                    visualItem.SetBgItem(bgIcon);
                }
            }    
        }

        StartCoroutine(IEShow());
    }    

    private IEnumerator IEShow()
    {
        for(int i =0;i< visualItems.Count;i++)
        {
            yield return new WaitForSeconds(0.25f);
            visualItems[i].show();
        }
    }    

}
