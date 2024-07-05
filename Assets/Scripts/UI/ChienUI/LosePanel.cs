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
using SpaceShip.Equipment;

public class LosePanel : UIElement
{
    [SerializeField] GameObject gContinue;
    [SerializeField] Button continueButton;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI chapterText;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] Image fillImageLevel;
    [SerializeField] GameObject levelContainer;
    [SerializeField] GameObject lootObject;

    [SerializeField] PlayerDataVariable playerDataVariable;
    [SerializeField] DataRewardConfigMap rewardConfigMap;
    [SpineAnimation] public string appear;
    [SpineAnimation] public string idle;
    private SkeletonGraphic skeAnim;
    private Spine.AnimationState skeState;
    private SaveLevelData _saveData;
    private int expCur;
    private BaseItem goldItem;
    private BaseItem expItem;
    private BaseItem[] equipmentMaterials;
    private Inventory inventory;
    private List<VisualItem> visualItems = new List<VisualItem>();
    private List<GameObject> equipmentItems = new List<GameObject>();
    [SerializeReference]
    private List<IReward> reward = new();
    [SerializeField] GameObject visualItemPrefab;
    [SerializeField] GameObject visualEquipmentPrefab;
    [SerializeField] Transform content;

    private void Awake()
    {
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;

        goldItem = GameDatabase.Instance.goldItem;
        expItem = GameDatabase.Instance.expItem;
        equipmentMaterials = GameDatabase.Instance.equipmentMaterials;
        inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
        expCur = inventory.GetQuantity(expItem);
    }
    private void OnEnable()
    {
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.GameLose);
        SoundManager.FastPlaySound(AudioConstant.LOSE_SFX);
        _saveData = Manager.Instance.saveData;
        MMEventManager.TriggerEvent(new ResultLoseEvent()
        {
            stage = _saveData.mapId,
            wave = _saveData.waveId
        });
        playerDataVariable.ClearSaveGame();
        //SetLevelText();
        SetWavetext();
        SetChapterText();
        PlayAnimAppear();
        UIManager.Instance.SetPlayerControll(false);

        if (Manager.Instance.saveData.canRevive == false)
        {
            Manager.Instance.saveData.canRevive = true;
        }
    }
    private void Start()
    {
        continueButton.onClick.AddListener(ClickContinueButton);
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
    private void SetLevelText()
    {
        levelContainer.SetActive(true);
        int levelCur = DataManager.Instance.currency.playerLevel;

        levelText.text = $"{levelCur}";
        int expNextLevel = GameDatabase.Instance.upgradeLevelConfig.GetRequireExpNextLevel(levelCur);
        int expPrevLevel = GameDatabase.Instance.upgradeLevelConfig.GetRequireExpPreLevel(levelCur);
        fillImageLevel.fillAmount = (expCur - expPrevLevel) * 1f / (expNextLevel - expPrevLevel);
        int rewardExp = GetExpRewardLose();
        expCur += rewardExp;
        Debug.Log("Expcur = " + expCur);

        if (expCur < expNextLevel)
        {
            fillImageLevel.DOFillAmount((expCur - expPrevLevel) * 1f / (expNextLevel - expPrevLevel), 2f).SetEase(Ease.Linear).OnComplete(() =>
            {
                StartCoroutine(IEShowReward());
            });
        }
        else
        {
            expPrevLevel = expNextLevel;
            expNextLevel = GameDatabase.Instance.upgradeLevelConfig.GetRequireExpNextLevel(levelCur);
            levelCur++;
            DataManager.Instance.currency.playerLevel++;
            DataManager.Instance.SaveData();
            fillImageLevel.DOFillAmount(1f, 1f).SetEase(Ease.Linear).OnComplete(() =>
            {
                levelText.text = $"{levelCur}";
                fillImageLevel.fillAmount = 0f;
                fillImageLevel.DOFillAmount((expCur - expPrevLevel) * 1.0f / (expNextLevel - expPrevLevel), 1f).SetEase(Ease.Linear).OnComplete(() =>
                {
                    StartCoroutine(IEShowReward());
                });
            });
        }
    }
    public int GetGoldRewardLose()
    {
        int result = 0;
        int indexMap = GameManager.Instance.mapPlay - 1;
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            result += rewardConfigMap.RandomGoldPerWave(indexMap, false);
        }

        result += (int)Manager.Instance.saveData.pickedGold;
        return result;
    }


    public List<int> GetFragmentRewardLose()
    {
        int indexMap = GameManager.Instance.mapPlay - 1;
        int countMat = equipmentMaterials.Length;
        List<int> result = Enumerable.Repeat(0, countMat).ToList();
        for (int i = 0; i < Manager.Instance.saveData.waveId; i++)
        {
            int r = UnityEngine.Random.Range(0, countMat);
            result[r] += rewardConfigMap.RandomFragmentPerWave(indexMap, false);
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
        waveText.text = $"{Manager.Instance.saveData.waveId}";
    }

    private void SetChapterText()
    {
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
        int amountExp = GetExpRewardLose();
        
        ItemInventoryReward expReward = new ItemInventoryReward()
        {
            item = expItem,
            amount = amountExp,
        };
        if(amountExp > 0 )
        {
            reward.Add(expReward);
        }

        int amountGold = GetGoldRewardLose();
        ItemInventoryReward goldReward = new ItemInventoryReward()
        {
            item = goldItem,
            amount = amountGold,
        };
        if( amountGold > 0 )
        {
            reward.Add(goldReward);
        }

        List<int> mats = GetFragmentRewardLose();
        for (int i = 0; i < equipmentMaterials.Length; i++)
        {
            if (mats[i] > 0)
            {
                ItemInventoryReward fragmentReward = new ItemInventoryReward()
                {
                    item = equipmentMaterials[i],
                    amount = mats[i],
                };
                reward.Add(fragmentReward);
            }
        }

        foreach (var rw in Manager.Instance.rewardDrop)
        {
            reward.Add(rw);
        }
    }

    private void ClaimReward()
    {
        for (int i = 0; i < reward.Count; i++)
        {
            reward[i].Claim();
        }
    }
    private void ShowReward()
    {
        for (int i = 0; i < reward.Count; i++)
        {
            
            if (reward[i] is ItemInventoryReward _reward)
            {
                if (_reward.item is CharacterEquipmentItem item)
                {
                    var obj = Instantiate(visualEquipmentPrefab, content);
                    obj.SetActive(false);
                    equipmentItems.Add(obj);
                    if (obj.TryGetComponent(out EquipmentUIShow itemUI))
                    {
                        var data = new EquipmentInfoUI();
                        data.equipmentItem = (CharacterEquipmentItem) _reward.item;
                        var itemInstance = (ItemInstance)_reward.extendData;
                        data.rarity = itemInstance.ItemRarity;
                        itemUI.SetData(data);
                    }
                } else
                {
                    var obj = Instantiate(visualItemPrefab, content);
                    obj.SetActive(true);
                    VisualItem visualItem = obj.GetComponent<VisualItem>();
                    visualItems.Add(visualItem);
                    visualItem.ShowAmountText(true, _reward.amount);
                    Sprite icon = _reward.item.GetIcon(0);
                    if (icon != null)
                    {
                        visualItem.SetIconItem(icon);
                    }
                    //Sprite bgIcon = _reward.item.GetIcon(1);
                    Sprite bgIcon = _reward.item.GetIcon("BG_1");
                    if (bgIcon != null)
                    {
                        visualItem.SetBgItem(bgIcon);
                    }
                }
            }
        }
    }

    private IEnumerator IEShowReward()
    {
        lootObject.SetActive(true);
        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < visualItems.Count; i++)
        {
            visualItems[i].show();
            yield return new WaitForSeconds(0.25f);
        }
        for (int i = 0; i < equipmentItems.Count; i++)
        {
            equipmentItems[i].SetActive(true);
            yield return new WaitForSeconds(0.25f);
        }
        gContinue.SetActive(true);
    }

}
