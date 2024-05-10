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
using Doozy.Runtime.UIManager.Triggers;
using Spine.Unity;
using Spine;

public class HomeView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI chapterName,levelText;
    [SerializeField] TextMeshProUGUI goldText, gemText, energyText;
    [SerializeField] Button settingBtn;
    [SerializeField] Button packCardBtn, growthPackBtn, dailyPackBtn, missionPackBtn, dailyRewardBtn, bagBtn, eventBtn;
    [SerializeField] Button showMapBtn,chapterRewardBtn, idleRewardBtn, playBtn;
    [SerializeField] Button battlePassBtn;
    [SerializeField] Image fillImageLevel;
    [SerializeField] GameEvent eventCommandShowBlockInput;
    [SerializeField] ListSkeletonDataMap listSkeDataMap;
    [SerializeField] Localize i2NameMap;
    public GameObjectVariable homeUIAddress;

    [SerializeField] Sprite selectSprite, defaultSprite;
    [SerializeField] Button shopBtn, inventoryBtn, battleBtn, specialModeBtn, talentTreeBtn;
    [SerializeField] SkeletonGraphic skeMap;
    [SerializeField] GameObject settingPanel;
    private ScreenChangeButton shopScreenChange, inventoryScreenChange, battleScreenChange, specialModeScreenChange, talentTreeScreenChange,curScreenChangeButton;
    
    private int currentMap;//map hien tai ,se choi
    private int mapUnlocked;//map da unlock
    private int playerLevel;
    private int expCur;
    private int expNeed;
    private int allMap;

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

        allMap = MapManager.Instance.NumberMap;
        if (GameDatabase.Instance.cheatSO.isOpenAllMap)
        {
            mapUnlocked = allMap + 1;
            dataSaveMap.mapUnlocked = mapUnlocked;
            DataManager.Instance.SaveData();
        }
        else
        {
            mapUnlocked = dataSaveMap.mapUnlocked;
        }
        //mapUnlocked = dataSaveMap.mapUnlocked;
        Debug.Log(mapUnlocked + "mapunlocked");

        currentMap = mapUnlocked > allMap ? allMap : mapUnlocked;
        SetTermNameMap(currentMap);
        Time.timeScale = 1f;

        shopScreenChange = shopBtn.gameObject.GetComponent<ScreenChangeButton>();
        inventoryScreenChange = inventoryBtn.gameObject.GetComponent<ScreenChangeButton>();
        battleScreenChange = battleBtn.gameObject.GetComponent<ScreenChangeButton>();
        specialModeScreenChange = specialModeBtn.gameObject.GetComponent<ScreenChangeButton>();
        talentTreeScreenChange = talentTreeBtn.gameObject.GetComponent<ScreenChangeButton>();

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
        curScreenChangeButton = battleScreenChange;
        battlePassBtn.onClick.AddListener(ClickBattlePassBtn);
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

        settingBtn.onClick.AddListener(OnClickSetting);

        _maps = MapManager.Instance.GetMaps();

        ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(this.currentMap - 1));

        SetMapPlay(currentMap);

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
        ShowComingSoon();
        return;

        if (curScreenChangeButton == talentTreeScreenChange) return;
        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        talentTreeScreenChange.ZoomInIcon();
        talentTreeScreenChange.ShowLeft(true);
        talentTreeScreenChange.ShowRight(false);

        curScreenChangeButton = talentTreeScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.TalentTreePanel);

    }

    private void ClickSpecialModeBtn()
    {
        ShowComingSoon();
        return;

        if (curScreenChangeButton == specialModeScreenChange) return;
        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        specialModeScreenChange.ZoomInIcon();
        specialModeScreenChange.ShowLeft(true);
        specialModeScreenChange.ShowRight(true);

        curScreenChangeButton = specialModeScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.SpecialModePanel);

    }

    private void ClickBattleBtn()
    {
        if (curScreenChangeButton == battleScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        battleScreenChange.ZoomInIcon();
        battleScreenChange.ShowLeft(true);
        battleScreenChange.ShowRight(true);

        curScreenChangeButton = battleScreenChange;

        HomeCanVas.Instance.SelectPopupBase();

    }

    private void ClickInventoryBtn()
    {
        ShowComingSoon();
        return;

        if (curScreenChangeButton == inventoryScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        inventoryScreenChange.ZoomInIcon();
        inventoryScreenChange.ShowLeft(true);
        inventoryScreenChange.ShowRight(true);

        curScreenChangeButton = inventoryScreenChange;


        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.InventoryPanel);

    }

    private void ClickShopBtn()
    {
        //CommingSoon
        ShowComingSoon();
        return;

        if (curScreenChangeButton == shopScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        shopScreenChange.ZoomInIcon();
        shopScreenChange.ShowLeft(false);
        shopScreenChange.ShowRight(true);

        curScreenChangeButton = shopScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.ShopPanel);
    }
   
    private void OnEnable()
    {
        //homeUIAddress.Value
    }

    public void SetVisualLevel(int level)
    {
        //string text = I2.Loc.LocalizationManager.GetTranslation(GameConst.HOME_LEVEL);
        //levelText.text = $"{text} {level}";
        levelText.text = $"Lv.{level}";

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
        ShowComingSoon();
    }

    private void ClickChapterRewardBtn()
    {
        ShowComingSoon() ;
    }
    private void ClickBattlePassBtn()
    {
        ShowComingSoon();
    }
    private void ClickShowMapBtn()
    {
        HomeCanVas.Instance.ShowMenuMapView();
    }

    private void ClickEventBtn()
    {
        ShowComingSoon();

    }

    private void ClickBagBtn()
    {
        ShowComingSoon();

    }

    private void ClickDailyRewardBtn()
    {
        ShowComingSoon();

    }

    private void ClickMissionCardBtn()
    {
        ShowComingSoon();

    }

    private void ClickDailyCardBtn()
    {
        ShowComingSoon();

    }

    private void ClickGrowthCardBtn()
    {
        ShowComingSoon();

    }

    private void ClickPackCardBtn()
    {
        ShowComingSoon();
    }

    private void ClickPlayButton()
    {
        dataSaveMap.mapCurrent = currentMap;
        DataManager.Instance.SaveData();
        PlayGame();
    }
    public void PlayGame()
    {
        eventCommandShowBlockInput?.Raise();
        SceneManager.LoadScene(GameConst.GAMEPLAY);
        playBtn.interactable = false;
    }
    private void OnDestroy()
    {
        battlePassBtn.onClick.RemoveListener(ClickBattlePassBtn);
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

        settingBtn.onClick.RemoveListener(OnClickSetting);

    }

    private void OnClickSetting()
    {
        settingPanel.SetActive(true);
    }    

    public void SetCurrentMap(int currentMap)
    {
        if(currentMap >allMap)
        {
            currentMap = allMap;
        }
        if(listSkeDataMap== null || listSkeDataMap.spritesMap.Count <=0)
        {
            Debug.LogError("Chua co List Sprite map");
            return;
        }    
        this.currentMap = currentMap;
        dataSaveMap.mapCurrent = this.currentMap;
        DataManager.Instance.SaveData();
        ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(this.currentMap - 1));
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
        if(index > allMap)
        {
            index = allMap;
        }    
        int curMapId = _maps.maps[index - 1].id;

        MapManager.Instance.SetCurMap(curMapId);
   }

    private void ShowComingSoon()
    {
        string content = I2.Loc.LocalizationManager.GetTranslation("UI/COMMINGSOON");
        NotiPanel.instance.SpawnNoti(content);
    }    

    private void ChangeSkeletonData(SkeletonDataAsset data)
    {
        if (skeMap == null || data == null)
        {
            return;
        }

        skeMap.skeletonDataAsset = data;
        skeMap.Initialize(true);
    }    
}
