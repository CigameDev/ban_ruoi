using Game02ToolEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using ScriptableObjectArchitecture;
using I2.Loc;
using DG.Tweening;
using SpaceShip.Core;
using SpaceShip.Data;
using Doozy.Runtime.Reactor.Easings;

public class HomeView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI chapterName,levelText;
    [SerializeField] TextMeshProUGUI goldText, gemText, energyText;
    [SerializeField] Button packCardBtn, growthPackBtn, dailyPackBtn, missionPackBtn, dailyRewardBtn, bagBtn, eventBtn;
    [SerializeField] Button showMapBtn,chapterRewardBtn, idleRewardBtn, playBtn;
    [SerializeField] Transform shopTf, inventoryTf, battleTf, specialModeTf, talentTreeTf;
    [SerializeField] Image iconMapImage,fillImageLevel;
    [SerializeField] GameEvent eventCommandShowBlockInput;
    [SerializeField] ListSpriteMap listSpriteMap;
    [SerializeField] Localize i2NameMap;
    public GameObjectVariable homeUIAddress;

    [SerializeField] Sprite selectSprite, defaultSprite;
    [SerializeField] Button shopBtn, inventoryBtn, battleBtn, specialModeBtn, talentTreeBtn;
    [SerializeField] float _time = 0.3f;
    [SerializeField] DG.Tweening.Ease ease;
    private Image shopImage, inventoryImage, battleImage, specialModeImage, talentTreeImage,curImage;
    private EffectButton shopEffect, inventoryEffect, battleEffect, specialModeEffect, talentTreeEffect, curEffect;
    private Vector2 smallSize = new Vector2();
    private Vector2 largeSize = new Vector2();
    
    private int currentMap;//map hien tai
    private int mapUnlocked;//map da unlock
    private int playerLevel;
    private int expCur;
    private int expNeed;

    private DataCurrency currency;
    private DataSaveMap dataSaveMap;
    public int CurrentMap => currentMap;
    private Maps _maps;
    [HideInInspector] public float goldAmount;
    [HideInInspector] public int gemAmount;
    [HideInInspector] public int energyAmount;


    private void Awake()
    {

        currency = DataManager.Instance.currency;
        dataSaveMap = DataManager.Instance.map;    

        mapUnlocked = dataSaveMap.mapUnlocked;
        currentMap = dataSaveMap.mapCurrent;
        if(!DataManager.Instance.IsHasLastSaved())
        {
            currentMap = mapUnlocked;
            dataSaveMap.mapCurrent = currentMap;
            DataManager.Instance.SaveData();
        }    

        SetTermNameMap(mapUnlocked);
        Time.timeScale = 1f;

        shopImage = shopBtn.gameObject.GetComponent<Image>();
        inventoryImage = inventoryBtn.gameObject.GetComponent<Image>();
        battleImage = battleBtn.gameObject.GetComponent<Image>();
        specialModeImage = specialModeBtn.gameObject.GetComponent<Image>();
        talentTreeImage = talentTreeBtn.gameObject.GetComponent<Image>();

        shopEffect = shopBtn.gameObject.GetComponentInChildren<EffectButton>();
        inventoryEffect = inventoryBtn.gameObject.GetComponentInChildren<EffectButton>();
        battleEffect = battleBtn.gameObject.GetComponentInChildren<EffectButton>();
        specialModeEffect = specialModeBtn.gameObject.GetComponentInChildren<EffectButton>();
        talentTreeEffect = talentTreeBtn.gameObject.GetComponentInChildren<EffectButton>();


        goldAmount = currency.goldNumber;
        gemAmount = currency.gem;
        energyAmount = currency.energyPoint;
        playerLevel = currency.playerLevel;
        expCur = currency.expCurrent;

        if(playerLevel < GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade.Count)
        {
            expNeed = GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade[playerLevel].expNeed;
        }
        else
        {
            expNeed = 5000;
        }


    }


    private void Start()
    {
        curImage = battleImage;
        curEffect = battleEffect;
        smallSize = shopImage.rectTransform.sizeDelta;
        largeSize = curImage.rectTransform.sizeDelta;

        packCardBtn.onClick.AddListener(ClickPackCardBtn);
        growthPackBtn.onClick.AddListener(ClickGrowthCardBtn);
        dailyPackBtn.onClick.AddListener(ClickDailyCardBtn);
        missionPackBtn.onClick.AddListener(ClickMissionCardBtn);
        dailyRewardBtn.onClick.AddListener(ClickDailyRewardBtn);
        bagBtn.onClick.AddListener(ClickBagBtn);
        eventBtn.onClick.AddListener(ClickEventBtn);
        showMapBtn.onClick.AddListener(ClickShowMapBtn);
        chapterRewardBtn.onClick.AddListener(ClickChapterRewardBtn);
        idleRewardBtn.onClick.AddListener(ClickIdleRewardBtn);
        playBtn.onClick.AddListener(ClickPlayButton);

        shopBtn.onClick.AddListener(ClickShopBtn);
        inventoryBtn.onClick.AddListener(ClickInventoryBtn);
        battleBtn.onClick.AddListener(ClickBattleBtn);
        specialModeBtn.onClick.AddListener(ClickSpecialModeBtn);
        talentTreeBtn.onClick.AddListener(ClickTalentTreeBtn);

        _maps = MapManager.Instance.GetMaps();
        iconMapImage.sprite = listSpriteMap.spritesMap[this.mapUnlocked - 1];


        SetMapPlay(mapUnlocked);

        SetGoldText();
        SetGemText();
        SetEnergyText();
        SetVisualLevel(playerLevel);

        if(expCur >=expNeed)
        {
            expCur -= expNeed;
            playerLevel++;

            currency.playerLevel = playerLevel;
            currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            SetVisualLevel(playerLevel );
        }
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.Home);
    }

    private void ClickTalentTreeBtn()
    {
        if (curImage == talentTreeImage) return;
        curImage.sprite = defaultSprite;
        curImage.rectTransform.DOSizeDelta(smallSize, _time).SetEase(ease);

        talentTreeImage.sprite = selectSprite;
        talentTreeImage.rectTransform.DOSizeDelta(largeSize, _time).SetEase(ease);
        curImage = talentTreeImage;

        curEffect.ZoomOutIcon();
        talentTreeEffect.ZoomInIcon();
        curEffect = talentTreeEffect;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.TalentTreePanel);

    }

    private void ClickSpecialModeBtn()
    {
        if(curImage == specialModeImage) return;
        curImage.sprite = defaultSprite;
        curImage.rectTransform.DOSizeDelta(smallSize, _time).SetEase(ease);

        specialModeImage.sprite = selectSprite;
        specialModeImage.rectTransform.DOSizeDelta(largeSize, _time).SetEase(ease);

        curImage = specialModeImage;
        curEffect.ZoomOutIcon();
        specialModeEffect.ZoomInIcon();
        curEffect = specialModeEffect;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.SpecialModePanel);

    }

    private void ClickBattleBtn()
    {
        if(curImage == battleImage) return;
        curImage.sprite = defaultSprite;
        curImage.rectTransform.DOSizeDelta(smallSize, _time).SetEase(ease);

        battleImage.sprite = selectSprite;
        battleImage.rectTransform.DOSizeDelta(largeSize, _time).SetEase(ease);

        curImage = battleImage;
        curEffect.ZoomOutIcon();
        battleEffect.ZoomInIcon();
        curEffect = battleEffect;

        HomeCanVas.Instance.SelectPopupBase();

    }

    private void ClickInventoryBtn()
    {
        if(curImage == inventoryImage) return;
        curImage.sprite = defaultSprite;
        curImage.rectTransform.DOSizeDelta(smallSize, _time).SetEase(ease);

        inventoryImage.sprite = selectSprite;
        inventoryImage.rectTransform.DOSizeDelta(largeSize, _time).SetEase(ease);

        curImage = inventoryImage;
        curEffect.ZoomOutIcon();
        inventoryEffect.ZoomInIcon();
        curEffect = inventoryEffect;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.InventoryPanel);

    }

    private void ClickShopBtn()
    {
        if(curImage == shopImage) return;
        curImage.sprite = defaultSprite;
        curImage.rectTransform.DOSizeDelta(smallSize, _time).SetEase(ease);

        shopImage.sprite = selectSprite;
        shopImage.rectTransform.DOSizeDelta(largeSize, _time).SetEase(ease);

        curImage = shopImage;
        curEffect.ZoomOutIcon();
        shopEffect.ZoomInIcon();
        curEffect = shopEffect;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.ShopPanel);
    }

    private void OnEnable()
    {
        //homeUIAddress.Value
    }

    public void SetVisualLevel(int level)
    {
        string text = I2.Loc.LocalizationManager.GetTranslation(GameConst.HOME_LEVEL);
        levelText.text = $"{text} {level}";

        int expCur = currency.expCurrent;
        int expNeed;
        if (playerLevel < GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade.Count)
        {
            expNeed = GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade[playerLevel].expNeed;
        }
        else
        {
            expNeed = 5000;
        }
        fillImageLevel.fillAmount = 1.0f*expCur/expNeed;
    }    
    private void ClickIdleRewardBtn()
    {
        
    }

    private void ClickChapterRewardBtn()
    {
        
    }

    private void ClickShowMapBtn()
    {
        HomeCanVas.Instance.ShowMenuMapView();
    }

    private void ClickEventBtn()
    {
        
    }

    private void ClickBagBtn()
    {
        
    }

    private void ClickDailyRewardBtn()
    {
        
    }

    private void ClickMissionCardBtn()
    {
        
    }

    private void ClickDailyCardBtn()
    {
        
    }

    private void ClickGrowthCardBtn()
    {
        
    }

    private void ClickPackCardBtn()
    {
        
    }

    private void ClickPlayButton()
    {
        DataManager.Instance.SaveData();
        PlayGame();
    }
    public void PlayGame()
    {
        eventCommandShowBlockInput?.Raise();
        SceneManager.LoadScene(GameConst.GAMEPLAY);
    }
    private void OnDestroy()
    {
        packCardBtn.onClick.RemoveListener(ClickPackCardBtn);
        growthPackBtn.onClick.RemoveListener(ClickGrowthCardBtn);
        dailyPackBtn.onClick.RemoveListener(ClickDailyCardBtn);
        missionPackBtn.onClick.RemoveListener(ClickMissionCardBtn);
        dailyRewardBtn.onClick.RemoveListener(ClickDailyRewardBtn);
        bagBtn.onClick.RemoveListener(ClickBagBtn);
        eventBtn.onClick.RemoveListener(ClickEventBtn);
        showMapBtn.onClick.RemoveListener(ClickShowMapBtn);
        chapterRewardBtn.onClick.RemoveListener(ClickChapterRewardBtn);
        idleRewardBtn.onClick.RemoveListener(ClickIdleRewardBtn);
        playBtn.onClick.RemoveListener(ClickPlayButton);

        shopBtn.onClick.RemoveListener(ClickShopBtn);
        inventoryBtn.onClick.RemoveListener(ClickInventoryBtn);
        battleBtn.onClick.RemoveListener(ClickBattleBtn);
        specialModeBtn.onClick.RemoveListener(ClickSpecialModeBtn);
        talentTreeBtn.onClick.RemoveListener(ClickTalentTreeBtn);
    }


    public void SetCurrentMap(int currentMap)
    {
       
        if(listSpriteMap== null || listSpriteMap.spritesMap.Count <=0)
        {
            Debug.LogError("Chua co List Sprite map");
            return;
        }    
        this.currentMap = currentMap;
        dataSaveMap.mapCurrent = this.currentMap;

        iconMapImage.sprite = listSpriteMap.spritesMap[this.currentMap -1];
        int curMapId = _maps.maps[this.currentMap - 1].id;

        MapManager.Instance.SetCurMap(curMapId);
    }    

    public void SetTermNameMap(int mapIndex)
    {
        i2NameMap.SetTerm(GameConst.MAP_NAME + mapIndex);
    }    
   
    public void SetGoldText()
    {
        goldText.text = $"{goldAmount}";
    }    
    public void SetGemText()
    {
        gemText.text = $"{gemAmount}";
    }    
    public void SetEnergyText()
    {
        energyText.text = $"{energyAmount}";
    }    

   public void SetMapPlay(int index)
   {
        int curMapId = _maps.maps[index - 1].id;

        MapManager.Instance.SetCurMap(curMapId);
    }
}
