using DG.Tweening;
using EazyEngine.UI;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] GameObject lootObject;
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
    private List<VisualItem> visualItems = new List<VisualItem>();
    private List<GameObject> equipmentItems = new List<GameObject>();
    private LevelRewardConfigVariable levelRewardConfigVariable;
    private int expCur;

    [SerializeReference]
    private List<IReward> reward = new List<IReward>();
    [SerializeField] GameObject visualItemPrefab;
    [SerializeField] GameObject visualEquipmentPrefab;
    [SerializeField] Transform content;
    [SerializeField] BaseItem category_Currency;
    [SerializeField] BaseItem category_Equipment;
    private void Awake()
    {
        skeAnim = GetComponentInChildren<SkeletonGraphic>();
        skeState = skeAnim.AnimationState;
        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
        goldItem = GameDatabase.Instance.goldItem;
        expItem = GameDatabase.Instance.expItem;
        equipmentMaterials = GameDatabase.Instance.equipmentMaterials;
        levelRewardConfigVariable = GameDatabase.instance.levelRewardConfigVariable;
        expCur = inventory.GetQuantity(expItem);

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

        PlayAnimAppear();
        SetReward();
        ClaimReward();
        ShowReward();

        GameDatabase.Instance.playerDataVariable.Value.StarterPackDataSave.ActiveStarterPack();
        GameDatabase.Instance.playerDataVariable.Raise();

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

    private IEnumerator AnimateExp()
    {
        levelContainer.SetActive(true);
        int levelCur = DataManager.Instance.currency.playerLevel;
        levelText.text = $"{levelCur}";
        int expPrevLevel = levelCur > 0 ? levelRewardConfigVariable.Value.levelRewardSlots[levelCur - 1].expTotal : 0;
        fillImageLevel.fillAmount = (expCur - expPrevLevel) * 1f / levelRewardConfigVariable.Value.levelRewardSlots[levelCur].exp;
        int rewardExp = GetExpRewardWin();
        int exptotal = expCur + rewardExp;

        while (exptotal >= levelRewardConfigVariable.Value.levelRewardSlots[levelCur].expTotal)
        {
            yield return fillImageLevel.DOFillAmount(1f, 1f).SetEase(Ease.Linear).WaitForCompletion();
            expCur = levelRewardConfigVariable.Value.levelRewardSlots[levelCur].expTotal;
            expPrevLevel = levelRewardConfigVariable.Value.levelRewardSlots[levelCur].expTotal;
            fillImageLevel.fillAmount = 0f;

            levelCur++;
            levelText.text = $"{levelCur}";
        }
        yield return fillImageLevel.DOFillAmount((exptotal - expPrevLevel) *1f/ levelRewardConfigVariable.Value.levelRewardSlots[levelCur].exp,1f).SetEase(Ease.Linear).WaitForCompletion();
        StartCoroutine(IEShowReward());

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
    public List<float> GetFragmentRewardWin()
    {
        int indexMap = GameManager.Instance.mapPlay - 1;
        int countMat = equipmentMaterials.Length;
        List<float> result = Enumerable.Repeat(0f, countMat).ToList();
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
        StartCoroutine(AnimateExp());
    }
    private void SetChapterText()
    {
        chapterText.text = $"Chapter {GameManager.Instance.mapPlay}";
    }

    private void SetReward()
    {
        ItemInventoryReward expReward = new ItemInventoryReward()
        {
            item = expItem,
            amount = GetExpRewardWin(),
        };
        reward.Add(expReward);

        ItemInventoryReward goldReward = new ItemInventoryReward()
        {
            item = goldItem,
            amount = GetGoldRewardWin(),
        };
        reward.Add(goldReward);

        List<float> mats = GetFragmentRewardWin();
        for (int i = 0; i < equipmentMaterials.Length; i++)
        {
            var amount = Mathf.RoundToInt(mats[i]);
            if (amount > 0)
            {
                ItemInventoryReward fragmentReward = new ItemInventoryReward()
                {
                    item = equipmentMaterials[i],
                    amount = amount,
                };
                reward.Add(fragmentReward);
            }
        }

        foreach(var rw in Manager.Instance.rewardDrop)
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
                        data.equipmentItem = (CharacterEquipmentItem)_reward.item;
                        var itemInstance = (ItemInstance)_reward.extendData;
                        data.rarity = itemInstance.ItemRarity;
                        itemUI.SetData(data);
                    }
                }
                else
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
