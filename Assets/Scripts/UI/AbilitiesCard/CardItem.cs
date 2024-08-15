using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;
using I2.Loc;
using MoreMountains.Tools;
using System;
using System.Linq;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using SpaceShip.Core;
using AudioManager;

[RequireComponent(typeof(CanvasGroup))]
public class CardItem : MonoBehaviour
{
    [SerializeField] Image iconCard;
    [SerializeField] Image abilityIcon;
    [SerializeField] Image bgImage;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] CardItemFadeAway cardItemFadeAway;
    [SerializeField] int idCardItem;

    [SerializeField] List<Image> listStarYellow;
    [SerializeField] Image titleNameImage,bgIconImage,bgIconImage2;
    [SerializeField] GameObject imageTienHoa;
    [SerializeField] GameObject iconAtkGroup;
    [SerializeField] GameObject selectImage;
    [SerializeField] GameObject haloSupreme;
    [SerializeField] GameObject newText;

    [SerializeField] GameObject starGroup, redStar;
    [SerializeField] GameObject adsImage;
    public List<Image> imageIconAtkList;
    public List<GameObject> parentIconAtkList;

    private Button btnSelect;
    public Button ButtonSelect=>btnSelect;
    private RectTransform rectTransform;

    private ICardData _item;
    private AbilityItem _cardDataShooterAbility;

    private Transform canvasTransform;

    private CardPanel cardPanel;
    private CardSelectEvo cardSelectEvo;

    public AbilityShooterConfig abilityShooterConfig;
    public List<AbilityUpgrade> upgradeOptions;
    public SelectCardNeedEvo dataOptions;
    public AbilityItem upgradeAbility;
    public int upgradeIndex;
    public int idAbility;

    private Coroutine coroutine;
   
    private void Awake()
    {
        cardPanel = GetComponentInParent<CardPanel>();
        cardSelectEvo = GetComponentInParent<CardSelectEvo>();
        btnSelect = GetComponent<Button>();
    }
    private void OnEnable()
    {
        btnSelect.interactable = true;
        ShowImageSelect(false);
        ShowAdsImage(false);

    }
    private void Start()
    {
        cardItemFadeAway = GameManager.Instance.CardItemFadeAway;
        btnSelect.onClick.AddListener(OnSelected);

        canvasTransform = transform.GetComponentInParent<Canvas>().transform;
    }

    public void FlickerStar(int levelAi)
    {
        if(coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }    
        coroutine = StartCoroutine(IEFilckerStar(levelAi));
    }    
    private IEnumerator IEFilckerStar(int levelAbi)
    {
        GameObject star;
        if(levelAbi <5)
        {
            star = listStarYellow[levelAbi].gameObject;
        }    
        else
        {
            star = redStar.gameObject;
        }    
        while(true)
        {
            star.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            star.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }    
   
    public void ShowStarGroup(bool isShow)
    {
        //card evo se khong co stargroup
        if(starGroup!=null)
        {
            starGroup.SetActive(isShow);
        }    
    }    

    public void ShowRedStar(bool isShow)
    {
        if(redStar!=null)
        {
            redStar.SetActive(isShow);
        }    
    }    
    public void ShowIconAtkGroup(bool isShow)
    {
        if (iconAtkGroup == null) return;
        iconAtkGroup.SetActive(isShow);
    }    
   
    public void UpdateUI(ICardData item)
    {

        if (imageTienHoa != null)
        {
            imageTienHoa.SetActive(false);
        }
        _item = item;

        string keyNameCode = GameConst.ABILITY_NAME + _item.GetNameCodeI2();
        string nameAbility = I2.Loc.LocalizationManager.GetTranslation(keyNameCode);
        if (abilityName != null)
        {
            abilityName.text = nameAbility;
        }

        _cardDataShooterAbility = null;
        upgradeOptions = null;
        ButtonSelect.interactable = true;
        if (item is not AbilityUpgrade)
        {
            var checkAbilityShooter = abilityShooterConfig.GetAbilityShooterByID(((AbilityItem)item).id);
            if (checkAbilityShooter != null)
            {
                _cardDataShooterAbility = (AbilityItem)item;
                if (_cardDataShooterAbility.acquired)
                {
                    var level = _cardDataShooterAbility.GetUpgradeLevel();
                    upgradeOptions = checkAbilityShooter.abilityShooterController.GetAllUpgradeLevel(level);
                    if (upgradeOptions.Count == 1)
                    {
                        _item = upgradeOptions[0];
                    }
                    else
                    {
                        //show ra tien hoa
                        imageTienHoa.SetActive(true);
                    }    
                }
                else
                {
                    _cardDataShooterAbility = null;
                }
            }
        }
        else
        {
            foreach (var upgradeId in upgradeAbility.GetUpgradeLog())
            {
                if (upgradeId == ((AbilityUpgrade)_item).id)
                {
                    ButtonSelect.interactable = false;
                    break;
                }
            }
        }


        string desAbility = I2.Loc.LocalizationManager.GetTranslation(GameConst.ABILITY_DES + _item.GetNameCodeI2());
        abilityDes.text = desAbility;

        if (_item.GetImageSprite() != null)
        {
            abilityIcon.sprite = _item.GetImageSprite();
        }
    }

    public void HideBtnSelect()
    {
        btnSelect.interactable = false;

        ShowAdsImage(false);

        ShowImageSelect(true);

    }    
    public bool IsEnableBtnSelect()
    {
        return btnSelect.interactable;
    }    
    private Vector3 _position = Vector3.zero;
    private void ReceiveReward()
    {
        if (cardPanel == null) return;//neu co quang cao ,xem quang cao xong nhan thuong ben duoi
        bool isShowEvoOptions = _cardDataShooterAbility != null && upgradeOptions.Count > 1;
        MMEventManager.TriggerEvent(new PressSelectCardEventData()
        {
            selectCard = _item,
            showEvoOptions = isShowEvoOptions
        });
        cardPanel.ShowRerollBtn(false);
        HideBtnSelect();
        DataPlayer.AddIDAbility(idAbility);
        ShowNewText(false);
        imageTienHoa.SetActive(false);
        ShowImageSelect(true);
        VisualHaloSupreme(false);
        if (GameDatabase.instance.gameSettingSO.isSkipSecondAbi)
        {
            cardPanel.HideAllButtonSelect();
        }
        else
        {
            if (cardPanel.numberAbilitySelect == 0)
            {
                cardPanel.ShowContinueButton();
                cardPanel.ShowAdsImage();
            }
            else
            {
                cardPanel.HideAllButtonSelect();
            }
            ShowAdsImage(false);
        }

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        int numberStar = Manager.Instance.GetLevelAbility(cardPanel.threeAbi[idCardItem]);
        if (numberStar < 5)
        {
            listStarYellow[numberStar].gameObject.SetActive(true);
        }
        else
        {
            redStar.gameObject.SetActive(true);
        }

        cardPanel.listIconMoveToPlane[cardPanel.numberAbilitySelect].gameObject.SetActive(true);
        cardPanel.listIconMoveToPlane[cardPanel.numberAbilitySelect].SetPosition(abilityIcon.gameObject.GetComponent<RectTransform>().position);
        cardPanel.listIconMoveToPlane[cardPanel.numberAbilitySelect].SetSpriteIcon(_item.GetImageSprite());
        cardPanel.listIconMoveToPlane[cardPanel.numberAbilitySelect].gameObject.SetActive(false);

        cardPanel.numberAbilitySelect++;
        if (isShowEvoOptions)//Show ra tien hoa(card evo)
        {
            //Show ra tien hoa va an cardPanel di
            cardPanel.HideCardPanel();
            MMEventManager.TriggerEvent(new SelectCardNeedEvo()
            {
                selectCard = _cardDataShooterAbility,
                upgrades = upgradeOptions.ToList()
            });
            return;
        }
        else if (_cardDataShooterAbility != null && upgradeOptions.Count == 1)//Attack nhung khong show ra tien hoa
        {
            Manager.Instance.UpgradeAbility(_cardDataShooterAbility, upgradeOptions[0].id);
        }
        else
        {
            if (_item is AbilityItem abilityItem)
            {
                //nhan vao lan dau hoac passive

                Manager.Instance.UpdateSelectedAbilities((AbilityItem)abilityItem.GetSourceData());

                if (abilityItem.abilityTag != AbilityTags.Special)
                {
                    cardPanel.listIconMove[cardPanel.numberAbilitySelect -1].gameObject.SetActive(true);
                    cardPanel.listIconMove[cardPanel.numberAbilitySelect -1].SetPosition(abilityIcon.gameObject.GetComponent<RectTransform>().position);
                    cardPanel.listIconMove[cardPanel.numberAbilitySelect -1].SetSpriteIcon(_item.GetImageSprite());
                }

                int index;
                if (abilityItem.abilityTag == AbilityTags.Shooter)
                {
                    index = Manager.Instance.GetIndexInListAtk(abilityItem);
                    _position = cardPanel.GetPosMoveToAtk(index);

                    int countAbiAtk = Manager.Instance.GetOwnedAbiAtkCount();
                    if (countAbiAtk == 4)
                    {
                        //kiem tra 2 cai con lai ,neu la attack va khong co trong list attack thi an di 
                        for (int i = 0; i < cardPanel.threeAbi.Count; i++)
                        {
                            if (cardPanel.threeAbi[i].abilityTag == AbilityTags.Shooter && !Manager.Instance.IsAtkInListAtk(cardPanel.threeAbi[i]))
                            {
                                cardPanel.HideButtonSelectIndex(i);
                            }
                        }
                    }
                    if (cardPanel.IsDisableAllBtnSelect())
                    {
                        cardPanel.OnClickContinueBtn();
                    }
                }
                else if (abilityItem.abilityTag == AbilityTags.Passive)
                {

                    index = Manager.Instance.GetIndexInListPassive(abilityItem);
                    _position = cardPanel.GetPosMoveToPassive(index);


                    int countPassiveAtk = Manager.Instance.GetOwnedAbiPassiveCount();
                    if (countPassiveAtk == 4 && Manager.Instance.GetLevelAbility(abilityItem) == 1)//neu full 4 va vua duoc them vao(1 sao)
                    {
                        //kiem tra 2 cai con lai ,neu la passive va khong co trong list passive thi an di
                        for (int i = 0; i < cardPanel.threeAbi.Count; i++)
                        {
                            if (cardPanel.threeAbi[i].abilityTag == AbilityTags.Passive && !Manager.Instance.isPassiveInListPassive(cardPanel.threeAbi[i]))
                            {
                                cardPanel.HideButtonSelectIndex(i);
                            }
                        }
                        if (cardPanel.IsDisableAllBtnSelect())
                        {
                            cardPanel.OnClickContinueBtn();
                        }
                    }
                }


                if (abilityItem.abilityTag != AbilityTags.Special)
                {

                    Action action = () =>
                    {
                        if (abilityItem.abilityTag == AbilityTags.Shooter)
                        {

                            int index = Manager.Instance.GetIndexInListAtk(abilityItem);
                            cardPanel.SetIconAtk(index, abilityItem.imageSprite);
                        }
                        else if (abilityItem.abilityTag == AbilityTags.Passive && Manager.Instance.GetLevelAbility(abilityItem) == 1)//neu la passive va vua duoc them vao
                        {

                            int index = Manager.Instance.GetIndexInListPassive(abilityItem);
                            cardPanel.SetIconPassive(index, abilityItem.imageSprite);
                        }
                    };

                    cardPanel.listIconMove[cardPanel.numberAbilitySelect - 1].MoveTo(_position, action);
                }
            }

        }
        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
        MMEventManager.TriggerEvent(new SelectCardEventData()
        {
            selectCard = _item
        });

        if (cardPanel.numberAbilitySelect == 1 && GameDatabase.instance.gameSettingSO.isSkipSecondAbi)
        {
            cardPanel.OnClickContinueBtn();
        }
        else if (cardPanel.numberAbilitySelect == 2 && !GameDatabase.instance.gameSettingSO.isSkipSecondAbi)
        {
            cardPanel.OnClickContinueBtn();
        }
    }
    private void OnSelected()
    {
        MMEventManager.TriggerEvent(new BlockInputData { show = true });

        if (cardPanel!=null)
        {
            if(cardPanel.numberAbilitySelect ==0)
            {
                //Debug.Log("Nhan card item lan 1");
                ReceiveReward();
            }    
            else
            {
                //Debug.Log("Nhan card item lan 2");
                //xem quang cao xong moi nhan reward
                ReceiveReward();
            }
        }
        else//card Evo
        {
            //Debug.Log("Nhan vao card Evo");

            //Nhan vao 1 trong 3 tien hoa ,an card evo di va show card panel ra 
            AbilityUpgrade abiUpdate = (AbilityUpgrade)_item;
            Manager.Instance.UpgradeAbility(upgradeAbility, abiUpdate.id);
            
            if (cardSelectEvo == null)
            {
                Debug.LogError("CardSelect Evo null, check again");
            }
            //cardSelectEvo.gameObject.SetActive(false);
            cardSelectEvo.Close();
            MessageDispatcher.SendMessage(EventsMessages.SHOW_CARD_PANEL);

            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
            MMEventManager.TriggerEvent(new SelectCardEventData()
            {
                selectCard = _item
            });
        }
    }

   
    public void VisualStarYellow(int numberStar)
    {
        for(int i=0;i< listStarYellow.Count;i++)
        {
            bool isShow = i < numberStar;
            listStarYellow[i].gameObject.SetActive(isShow);
        }
    }

    public void VisualBGImage(Sprite sprite)
    {
        bgImage.sprite = sprite;
    }    

    public void UpdateBGTitleName(Sprite sprite)
    {
        titleNameImage.sprite = sprite;
    }
   
    public void UpdateIconCard(Sprite sprite)
    {
        if (iconCard == null || sprite == null) return;
        iconCard.sprite = sprite;
        iconCard.SetNativeSize();
    }
    public void UpdateBGIcon(Sprite sprite)
    {
        bgIconImage.sprite = sprite;
    }
    public void UpdateBGIcon2(Sprite sprite)
    {
        bgIconImage2.sprite = sprite;
    }
    public void ShowAdsImage(bool isShow)
    {
        if (adsImage == null) return;
        adsImage.SetActive(isShow);
    }    
    public void ShowImageSelect(bool isShow)
    {
        if (selectImage == null) return;
        selectImage.SetActive(isShow);
    }    
   
    public void ShowNewText(bool isShow)
    {
        if(newText == null) return;
        newText.SetActive(isShow);
    }   
    public void VisualHaloSupreme(bool isShow)
    {
        if(haloSupreme == null) return;
        haloSupreme.SetActive(isShow);
    }    

}

public interface ICardData
{
    string GetName();
    string GetNameCodeI2();
    string GetDescription();
    IEnumerable<AbilitiParams> GetAbilityParam();
    Sprite GetImageSprite();
    object GetSourceData();
}


[Serializable]
public struct PressSelectCardEventData
{
    public ICardData selectCard;
    public bool showEvoOptions;
    public int abilityId;
    public AbilityItem abiData;
}

[Serializable]
public struct SelectCardEventData
{
    public ICardData selectCard;
}

[Serializable]
public struct SelectCardNeedEvo
{
    public ICardData selectCard;
    public List<AbilityUpgrade> upgrades;
}

[Serializable]
public class AbilitySupremeShowEvent
{
    public int abilityId;
    public AbilityItem abiData;
}