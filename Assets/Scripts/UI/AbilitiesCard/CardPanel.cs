using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;
using I2.Loc;
using MoreMountains.Tools;
using SpaceShip.Core;
using SpaceShip.UI;

public class CardPanel : PopupBase,MMEventListener<SelectedAbilitiesEvent>
{
    [SerializeField] List<CardItem> cardItems;

    [SerializeField] Button btnReRoll;

    [SerializeField] Button btnShowListAbilities;

    [SerializeField] AbilitiesPanel _abilitiesPanel;

    [SerializeField] Transform abilitiesWrapper;

    [SerializeField] GameObject abilityPrefab;

    [SerializeField] Button toolTipBg;

    [SerializeField] Button listBg;

    [SerializeField] Button closeButton;

    [SerializeField] TextMeshProUGUI levelText;

    [SerializeField] Localize localizeNameToolTip;

    [SerializeField] Localize localizeDesToolTip;

    [SerializeField] LocalizationParamsManager paramsI2DesToolTip;

    [SerializeField] List<Image> listIconAtkOwned;
    public List<Image> ListIconAtkOwned => listIconAtkOwned;

    [SerializeField] List<Image> listIconPassiveOwned;

    [SerializeField] List<RectTransform> listRectTfAtk;
    [SerializeField] List<RectTransform> listRectTfPassive;
    public int numberAbilitySelect { get; set; }
    public List<IconMoveToPlane> listIconMoveToPlane;
    public List<IconMove> listIconMove;


    private List<ICardData> threeAbilities = new();

    private List<SelectedAbilityItem> listSelectedAbilities = new();

    [SerializeField] private Sprite titleNamePassive, titleNameAttack, titleNameSupreme, bgNormal, bgSupreme;
    [SerializeField] private Sprite iconCardAtk, iconCardPassive, iconCardSupreme;

    [SerializeField] private Sprite bgIconAttack, bgIconPassive, bgIconSupreme;
    [SerializeField] private Sprite bgIconAttack2, bgIconPassive2;

    [SerializeField] private Button continueBtn;
    [SerializeField] private GameObject selectText;

    [HideInInspector] public List<AbilityItem> threeAbi;

    private bool canClickContinueButton;
    private void OnEnable()
    {
        numberAbilitySelect = 0;
        canClickContinueButton = true;
        continueBtn.gameObject.SetActive(false);
        MessageDispatcher.AddListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
        MessageDispatcher.AddListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);
        MessageDispatcher.AddListener(EventsMessages.SHOW_CARD_PANEL, OnShowCardPanel);


        VisualIconAtk(Manager.Instance.GetNumberAtkAbiOwned());
        VisualIconPassive(Manager.Instance.GetNumberPassiveAbiOwned());

        levelText.text = "Lv." + Manager.Instance.UpgradeLevel;

        ShowRerollBtn(true);
        btnReRoll.interactable = true;
        ShowSelectText(true);
        
        MMEventManager.AddListener(this);
    }



    private void Start()
    {
        MMEventManager.RemoveListener(this);
        btnReRoll.onClick.AddListener(OnClickReRoll);
        btnShowListAbilities.onClick.AddListener(OnShowListAbilities);
        toolTipBg.onClick.AddListener(OnToolTipClick);
        listBg.onClick.AddListener(OnToolTipClick);
        closeButton.onClick.AddListener(OnClickCloseButton);
        continueBtn.onClick.AddListener(OnClickContinueBtn);
    }



    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
        MessageDispatcher.RemoveListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);
        MessageDispatcher.RemoveListener(EventsMessages.SHOW_CARD_PANEL, OnShowCardPanel);
        MMEventManager.TriggerEvent(new BlockInputData { show = false });

    }

    private void OnDestroy()
    {
        btnReRoll.onClick.RemoveListener(OnClickReRoll);
        btnShowListAbilities.onClick.RemoveListener(OnShowListAbilities);
        toolTipBg.onClick.RemoveListener(OnToolTipClick);
        listBg.onClick.RemoveListener(OnToolTipClick);
        closeButton.onClick.RemoveListener(OnClickCloseButton);
    }

    public void HideAllButtonSelect()
    {
        for (int i = 0; i < cardItems.Count; i++)
        {
            cardItems[i].HideBtnSelect();
        }
    }
    public bool IsDisableAllBtnSelect()
    {
        for (int i = 0; i < cardItems.Count; i++)
        {
            if (cardItems[i].IsEnableBtnSelect()) return false;
        }
        return true;
    }
    public void HideButtonSelectIndex(int index)
    {
        cardItems[index].HideBtnSelect();
    }
    public void Show()
    {
        //gameObject.SetActive(true);
        Open();
        Manager.Instance.ReRoll();
        StartCoroutine(GetAbilities());
        //GetThreeAbilities();
    }

    //private void GetThreeAbilities()
    //{
    //    threeAbi = Manager.Instance.GetThreeAbilities();
    //    threeAbilities = threeAbi.Cast<ICardData>().ToList();

    //    for (int i = 0; i < cardItems.Count; i++)
    //    {
    //        if (threeAbi[0].abilityTag == AbilityTags.Special)
    //        {
    //            if (i == 2)
    //            {
    //                cardItems[2].gameObject.SetActive(false);
    //                continue;
    //            }
    //        }
    //        else
    //        {
    //            if (i != 0)
    //            {
    //                if (threeAbi[i].abilityTag == AbilityTags.Special)
    //                {
    //                    cardItems[i].gameObject.SetActive(false);
    //                    continue;
    //                }
    //            }
    //        }

    //        cardItems[i].gameObject.SetActive(true);

    //        bool isAbiSupreme = Manager.Instance.IsAbiSupreme(threeAbi[i]);
    //        if (isAbiSupreme)
    //        {
    //            //neu la toi thuong doi bg sang toi thuong
    //            cardItems[i].VisualBGImage(bgSupreme);
    //            cardItems[i].ShowRedStar(true);
    //            cardItems[i].ShowStarGroup(false);
    //        }
    //        else
    //        {
    //            //bg binh thuong
    //            cardItems[i].VisualBGImage(bgNormal);
    //            cardItems[i].ShowRedStar(false);
    //            cardItems[i].ShowStarGroup(true);
    //        }

    //        int numberStarYellow = Manager.Instance.GetLevelAbility(threeAbi[i]);
    //        if (threeAbi[i].abilityTag != AbilityTags.Special)
    //        {
    //            cardItems[i].FlickerStar(numberStarYellow);
    //            cardItems[i].VisualStarYellow(numberStarYellow);
    //        }

    //        if (threeAbi[i].abilityTag == AbilityTags.Shooter)
    //        {
    //            cardItems[i].UpdateBGTitleName(titleNameAttack);
    //            cardItems[i].ShowIconAtkGroup(false);
    //            if (isAbiSupreme)
    //            {
    //                cardItems[i].UpdateBGIcon(bgIconSupreme);
    //            }
    //            else
    //            {
    //                cardItems[i].UpdateBGIcon(bgIconAttack);
    //            }
    //        }
    //        else if (threeAbi[i].abilityTag == AbilityTags.Passive)
    //        {
    //            cardItems[i].UpdateBGTitleName(titleNamePassive);
    //            cardItems[i].UpdateBGIcon(bgIconPassive);
    //            //Update Atk duoc ho tro o day,show ra 
    //            cardItems[i].ShowIconAtkGroup(true);
    //            int count = threeAbi[i].passiveMatchingWithAttackIds.Length;
    //            for (int j = 0; j < 3; j++)
    //            {
    //                if (j < count)
    //                {
    //                    //Show
    //                    //cardItems[i].imageIconAtkList[j].gameObject.SetActive(true);
    //                    cardItems[i].parentIconAtkList[j].SetActive(true);
    //                    int idPassive = threeAbi[i].passiveMatchingWithAttackIds[j];
    //                    Sprite sprite = Manager.Instance.GetSpriteAtkOwnedById(idPassive);
    //                    if (sprite != null)
    //                    {
    //                        cardItems[i].imageIconAtkList[j].sprite = sprite;
    //                    }
    //                }
    //                else
    //                {
    //                    //Hide
    //                    //cardItems[i].imageIconAtkList[j].gameObject.SetActive(false);
    //                    cardItems[i].parentIconAtkList[j].SetActive(false);
    //                }
    //            }


    //        }
    //        else if (threeAbi[i].abilityTag == AbilityTags.Special)
    //        {
    //            cardItems[i].ShowRedStar(false);
    //            cardItems[i].ShowStarGroup(false);
    //            cardItems[i].ShowIconAtkGroup(false);

    //        }
    //    }
    //    UpdateUI();
    //}    
    private IEnumerator GetAbilities()
    {
        Manager.Instance.GetAbilitiesFromPool2();
        yield return new WaitUntil(() => Manager.Instance.AvailableAbilities().Count == 3);

        //List<AbilityItem> listAbi = Manager.Instance.AvailableAbilities();
        threeAbi = Manager.Instance.AvailableAbilities();
        threeAbilities = threeAbi.Cast<ICardData>().ToList();

        for (int i = 0; i < cardItems.Count; i++)
        {
            if (threeAbi[0].abilityTag == AbilityTags.Special)
            {
                if (i == 2)
                {
                    //hoi mau va nhan vang khong can showReroll
                    ShowRerollBtn(false);
                    cardItems[2].gameObject.SetActive(false);
                    continue;
                }
            }
            else
            {
                if (i != 0)
                {
                    if (threeAbi[i].abilityTag == AbilityTags.Special)
                    {
                        cardItems[i].gameObject.SetActive(false);
                        continue;
                    }
                }
            }
            cardItems[i].idAbility = threeAbi[i].id;
            bool isShowNewText = !DataPlayer.alldata.usedAbilityIDs.Contains(threeAbi[i].id);
            cardItems[i].ShowNewText(isShowNewText);
            cardItems[i].gameObject.SetActive(true);

            bool isAbiSupreme = Manager.Instance.IsAbiSupreme(threeAbi[i]);
            if (isAbiSupreme)
            {
                MMEventManager.TriggerEvent(new AbilitySupremeShowEvent()
                {
                    abilityId = threeAbi[i].id,
                    abiData = threeAbi[i]
                });
                //neu la toi thuong doi bg sang toi thuong
                cardItems[i].VisualBGImage(bgSupreme);
                cardItems[i].VisualHaloSupreme(true);
                cardItems[i].ShowRedStar(true);
                cardItems[i].ShowStarGroup(false);
            }
            else
            {
                //bg binh thuong
                cardItems[i].VisualBGImage(bgNormal);
                cardItems[i].VisualHaloSupreme(false);
                cardItems[i].ShowRedStar(false);
                cardItems[i].ShowStarGroup(true);
            }

            int numberStarYellow = Manager.Instance.GetLevelAbility(threeAbi[i]);
            if (threeAbi[i].abilityTag != AbilityTags.Special)
            {
                cardItems[i].FlickerStar(numberStarYellow);
                cardItems[i].VisualStarYellow(numberStarYellow);
            }

            if (threeAbi[i].abilityTag == AbilityTags.Shooter)
            {
                cardItems[i].ShowIconAtkGroup(false);
                if (isAbiSupreme)
                {
                    cardItems[i].UpdateBGIcon(bgIconSupreme);
                    cardItems[i].UpdateBGIcon2(bgIconAttack2);
                    cardItems[i].UpdateIconCard(iconCardSupreme);
                    cardItems[i].UpdateBGTitleName(titleNameSupreme);

                }
                else
                {
                    cardItems[i].UpdateBGIcon(bgIconAttack);
                    cardItems[i].UpdateBGIcon2(bgIconAttack2);
                    cardItems[i].UpdateIconCard(iconCardAtk);
                    cardItems[i].UpdateBGTitleName(titleNameAttack);
                }
            }
            else if (threeAbi[i].abilityTag == AbilityTags.Passive)
            {
                cardItems[i].UpdateBGTitleName(titleNamePassive);
                cardItems[i].UpdateBGIcon(bgIconPassive);
                cardItems[i].UpdateBGIcon2(bgIconPassive2);
                cardItems[i].UpdateIconCard(iconCardPassive);

                //Update Atk duoc ho tro o day,show ra 
                cardItems[i].ShowIconAtkGroup(true);
                int count = threeAbi[i].passiveMatchingWithAttackIds.Length;
                bool isShowAtkGroup = false;
                for (int j = 0; j < 3; j++)
                {
                    if (j < count)
                    {
                        //hien
                        //cardItems[i].imageIconAtkList[j].gameObject.SetActive(true);
                        cardItems[i].parentIconAtkList[j].SetActive(true);
                        int idAttack = threeAbi[i].passiveMatchingWithAttackIds[j];
                        if(!Manager.Instance.IsAbilityIdInListShooter(idAttack))
                        {
                            cardItems[i].parentIconAtkList[j].SetActive(false);
                        }
                        else
                        {
                            isShowAtkGroup = true;
                            Sprite sprite = Manager.Instance.GetSpriteAtkOwnedById(idAttack);
                            if (sprite != null)
                            {
                                cardItems[i].imageIconAtkList[j].sprite = sprite;
                            }
                        }    
                    }
                    else
                    {
                        //an 
                        //cardItems[i].imageIconAtkList[j].gameObject.SetActive(false);
                        cardItems[i].parentIconAtkList[j].SetActive(false);
                    }
                }
                cardItems[i].ShowIconAtkGroup(isShowAtkGroup);

            }
            else if (threeAbi[i].abilityTag == AbilityTags.Special)
            {
                cardItems[i].ShowRedStar(false);
                cardItems[i].ShowStarGroup(false);
                cardItems[i].ShowIconAtkGroup(false);

            }
        }
        UpdateUI();
    }

    public void Hide()
    {
        Manager.Instance.ClearAbilitiesList();
        gameObject.SetActive(false);
    }

    public void UpdateUI()
    {
        for (var i = 0; i < cardItems.Count; i++)
        {
            cardItems[i].UpdateUI(threeAbilities[i]);

        }
    }
    public void OnClickContinueBtn()
    {
        if (canClickContinueButton == false) return;
        continueBtn.gameObject.SetActive(false);
        canClickContinueButton = false;
        for (int i = 0; i < numberAbilitySelect; i++)
        {
            listIconMoveToPlane[i].gameObject.SetActive(true);
            listIconMoveToPlane[i].MoveToPlane();
        }

        UIManager.Instance.SetPlayerControll(true);

        MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, false, 0.5f);

        MessageDispatcher.SendMessage(EventsMessages.HIDE_CARD_PANEL, 0.5f);

        bool levelUp = Manager.Instance.levelUpNumb <= 0f;
        if (levelUp)
        {
            int curWave = Manager.Instance.saveData.waveId;//nhan continue thi no da cong 1 roi 
            Debug.Log("Wavevvvvvvvvvvvvvvvv " + curWave);
            bool isMotherShip = GameManager.Instance.IsWaveMotherShip(curWave);
            if (isMotherShip)
            {
                //show ra wave mother ship
                GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.Mothership);
            }
            else
            {
                MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 2f);
            }
        }
        else
        {
            MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, false, 2f);
            //continue show selectcard
        }
        //MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, Manager.Instance.levelUpNumb <= 0, 2f);
        //GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
    }

    public void OnReRoll(bool cheat = false)
    {
        MMEventManager.TriggerEvent(new ReRollCardEvent()
        {
            isCheat = cheat
        });
        Manager.Instance.ReRoll();
        StartCoroutine(GetAbilities());
    }
    public void CheatReroll()
    {
        if (this.gameObject.activeInHierarchy == false) return;
        OnReRoll(true);
    }
    private void OnClickReRoll()
    {
        GameGlobalManager.ShowRewardAdsProxy("reroll", () =>
        {
            ReceiRewardReRoll();
        }, null, null);
    }    

    private void ReceiRewardReRoll()
    {
        ShowRerollBtn(false);
        OnReRoll();
    }
    private void RewardNoReady()
    {
        string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/RewardAds_NoReady");
        NotiPanel.instance.SpawnNoti(content);
    }
    public void OnShowListAbilities()
    {
        var selectedAbilities = Manager.Instance.GetSelectedAbilities();
        _abilitiesPanel.Open();
        for (var i = 0; i < selectedAbilities.Count; i++)
        {
            if (i >= listSelectedAbilities.Count)
            {
                var itemObj = Instantiate(abilityPrefab, abilitiesWrapper);
                itemObj.SetActive(true);
                if (itemObj.TryGetComponent(out SelectedAbilityItem item))
                {
                    item.UpdateUI(selectedAbilities[i]);
                    listSelectedAbilities.Add(item);
                }
            }
        }
    }

    private void OnCheckSelectedItem(IMessage msg)
    {
        AbilityItem ability = (AbilityItem)msg.Data;
        //toolTipBg.gameObject.SetActive(true);
        toolTipBg.transform.parent.gameObject.SetActive(true);

        if (localizeNameToolTip == null) Debug.LogError("localizeNameToolTip = null");
        localizeNameToolTip.SetTerm(ability.nameCodeI2 + "_NAME");

        if (localizeDesToolTip == null) Debug.LogError("localizeDesToolTip = null");
        localizeDesToolTip.SetTerm(ability.nameCodeI2 + "_DES");

        if (paramsI2DesToolTip == null) Debug.LogError("paramsI2DesToolTip = null");
        foreach (AbilitiParams abilitiParam in ability.abilitiParams)
        {
            paramsI2DesToolTip.SetParameterValue(abilitiParam.key.ToString(), abilitiParam.valueAbilitiParams.ToString());
        }

    }

    private void OnToolTipClick()
    {
        toolTipBg.transform.parent.gameObject.SetActive(false);
    }

    private void OnClickCloseButton()
    {
        toolTipBg.transform.parent.gameObject.SetActive(false);
        _abilitiesPanel.Close();
    }

    private void OnHideCardPanel(IMessage msg)
    {
        canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
        {
            this.gameObject.SetActive(false);
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
        });
    }

    private void OnShowCardPanel(IMessage rMessage)
    {
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.SelectingAbility);
        canvasGroup.interactable = true;
        if(GameDatabase.instance.gameSettingSO.isSkipSecondAbi)
        {
            OnClickContinueBtn();
        }
        else
        {
            if(numberAbilitySelect == 1)
            {
                canvasGroup.alpha = 1f;//show len de cho chon tiep
            }    
            else if(numberAbilitySelect == 2)
            {
                OnClickContinueBtn();
            }
        }    
    }
    public void HideCardPanel()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
    }
    public void VisualIconAtk(int numberAtkOwned)
    {
        for (int i = 0; i < 4; i++)
        {
            if (i < numberAtkOwned)
            {
                listIconAtkOwned[i].gameObject.SetActive(true);
                AbilityItem abi = Manager.Instance.ShooterAbiOwned[i];
                listIconAtkOwned[i].sprite = abi.imageSprite;
                if (Manager.Instance.GetLevelAbility(abi) > 5)
                {
                    int id = abi.id;
                    //var abiCtrl = PlaneController.Instance.abilityShooterControllers.FirstOrDefault(x => x.idAbility == id);
                    Sprite spriteAbi = Manager.Instance.GetSpriteFinalAbility(abi);
                    if(spriteAbi != null)
                    {
                        listIconAtkOwned[i].sprite = Manager.Instance.GetSpriteFinalAbility(abi);
                    }
                }

            }
            else
            {
                listIconAtkOwned[i].gameObject.SetActive(false);
            }
        }
    }
   
    public void VisualIconPassive(int numberPassiveOwned)
    {
        for (int i = 0; i < 4; i++)

        {
            if (i < numberPassiveOwned)
            {
                listIconPassiveOwned[i].gameObject.SetActive(true);
                listIconPassiveOwned[i].sprite = Manager.Instance.PassiveAbiOwned[i].imageSprite;
            }
            else
            {
                listIconPassiveOwned[i].gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator CoroutineShowContinueBtn()
    {
        ShowSelectText(false);
        yield return new WaitForSeconds(GameConst.DELAY_BUTTON_CONTINUE);
        continueBtn.gameObject.SetActive(true);
    }
    public void ShowContinueButton()
    {
        StartCoroutine(CoroutineShowContinueBtn());
    }
    public void HideReroll()
    {
        btnReRoll.gameObject.SetActive(false);
    }

    public void ShowRerollBtn(bool isShow)
    {
        btnReRoll.gameObject.SetActive(isShow);
    }

    public Vector3 GetPosMoveToAtk(int index)
    {
        return listRectTfAtk[index].position;
    }
    public Vector3 GetPosMoveToPassive(int index)
    {
        return listRectTfPassive[index].position;
    }

    public void SetIconAtk(int index, Sprite icon)
    {
        listIconAtkOwned[index].gameObject.SetActive(true);
        listIconAtkOwned[index].sprite = icon;
    }

    public void SetIconPassive(int index, Sprite icon)
    {
        listIconPassiveOwned[index].gameObject.SetActive(true);
        listIconPassiveOwned[index].sprite = icon;
    }

    internal void ShowAdsImage()
    {
        for (int i = 0; i < cardItems.Count; i++)
        {
            cardItems[i].ShowAdsImage(true);
        }
    }

    public void ShowSelectText(bool isShow)
    {
        selectText.SetActive(isShow);
    }

    public void OnMMEvent(SelectedAbilitiesEvent eventType)
    {
    }
}

[Serializable]
public struct ReRollCardEvent
{
    public bool isCheat;
}
