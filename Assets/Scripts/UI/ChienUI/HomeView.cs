using AudioManager;
using DG.Tweening;
using EazyEngine.UI;
using Game02ToolEditor;
using I2.Loc;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.BG_Database;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.UI;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
#if !UNITY_EDITOR
using SpaceShip.SDK;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ZUnityIAP;

[DefaultExecutionOrder(-100)]
public class HomeView : MonoBehaviour
{
    public static HomeView Instance { get; private set; }

    [SerializeField] TextMeshProUGUI timeCoolDown;
    [SerializeField] TextMeshProUGUI chapterName, levelText;
    [SerializeField] TextMeshProUGUI goldText, gemText, energyText, textEnergyStart, textEnergyReduce;
    [SerializeField] TextMeshProUGUI wavesCompletedText;
    [SerializeField] Button settingBtn,starterPackBtn;
    [SerializeField] Button packCardBtn, growthPackBtn, dailyPackBtn, missionPackBtn, dailyRewardBtn, bagBtn, eventBtn;
    [SerializeField] Button showMapBtn, chapterRewardBtn, idleRewardBtn, playBtn;
    [SerializeField] Button battlePassBtn;
    [SerializeField] Button energyButton;
    [SerializeField] Image fillImageLevel;
    [SerializeField] GameEvent eventCommandShowBlockInput, eventShowLoadingScreen;
    [SerializeField] ListSkeletonDataMap listSkeDataMap;
    [SerializeField] Localize i2NameMap;
    [SerializeField] SupplyBoxPanel supplyBoxPanel;
    public GameObjectVariable homeUIAddress;

    [SerializeField] Sprite selectSprite, defaultSprite;
    [SerializeField] Button shopBtn, inventoryBtn, battleBtn, specialModeBtn, talentTreeBtn;
    [SerializeField] SkeletonGraphic skeMap;
    [SerializeField] GameObject energyPanel, chapterRewardPanel;
    [SerializeField] GameObject starterPackPanel;
    [SerializeField] UIElement energyPopup, settingPopup;
    [SerializeField] RectTransform rectFlyEnergy;
    [SerializeField] ChapterRewardConfigVariable chapterRewardConfigVariable;
    [SerializeField] GameObject notiChapterReward;
    List<MapData> listMapData = new List<MapData>();
    Coroutine coroutineCooldown;

    float unitTime;
    public float timeToRecoverEnergy { get; private set; }
    public EnergySO energySO;
    public PlaneDataVariable planeDataVariable;

    private LevelRewardConfigVariable levelRewardConfigVariable;
    private Inventory inventory;
    private BaseItem expItem,energyItem;
    private ScreenChangeButton shopScreenChange, inventoryScreenChange, battleScreenChange, specialModeScreenChange, talentTreeScreenChange, curScreenChangeButton;

    public ScreenChangeButton CurScreenChangeButton => curScreenChangeButton;
    public int mapSelected { get; set; }//map hien tai ,se choi
    private int mapUnlocked;//map da unlock
    private int allMap;

    private CanvasGroup canvasGroup;
    private DataCurrency currency;
    private DataSaveMap dataSaveMap;
    private Maps _maps;

    private PlayerDataVariable playerDataVariable;
    private float timeToFullEnergy;
    private bool isRecoverEnergy = false;
    public bool IsRecoverEnergy => isRecoverEnergy;

    [HideInInspector] public int energyAmount;

    [SerializeField] LongVariable goldVariable, gemVariable;
    [SerializeField] IntVariable energyVariable;
      

    private void Awake()
    {
        Instance = this;
        IsPlaying = false;
        canvasGroup = GetComponent<CanvasGroup>();
        currency = DataManager.Instance.currency;
        dataSaveMap = DataManager.Instance.map;
        levelRewardConfigVariable = GameDatabase.Instance.levelRewardConfigVariable;
        playerDataVariable = GameDatabase.Instance.playerDataVariable;

        allMap = MapManager.Instance.NumberMap;
        listMapData = MapManager.Instance.GetMaps().maps;

        if (GameDatabase.Instance.gameSettingSO.isOpenAllMap)
        {
            mapUnlocked = allMap + 1;
            dataSaveMap.mapUnlocked = mapUnlocked;
            DataManager.Instance.SaveData();
        }
        else
        {
            mapUnlocked = dataSaveMap.mapUnlocked;
        }
        Debug.Log(mapUnlocked + "mapunlocked");

        mapSelected = mapUnlocked > allMap ? allMap : mapUnlocked;
        SetTermNameMap(mapSelected);
        Time.timeScale = 1f;

        shopScreenChange = shopBtn.gameObject.GetComponent<ScreenChangeButton>();
        inventoryScreenChange = inventoryBtn.gameObject.GetComponent<ScreenChangeButton>();
        battleScreenChange = battleBtn.gameObject.GetComponent<ScreenChangeButton>();
        specialModeScreenChange = specialModeBtn.gameObject.GetComponent<ScreenChangeButton>();
        talentTreeScreenChange = talentTreeBtn.gameObject.GetComponent<ScreenChangeButton>();

        energyAmount = currency.energyPoint;
        curScreenChangeButton = battleScreenChange;
    }
    private void Start()
    {
        MMEventManager.TriggerEvent(new LoadNewSceneEvent());

        //battlePassBtn.onClick.AddListener(ClickBattlePassBtn);
        //packCardBtn.onClick.AddListener(ClickPackCardBtn);
        //growthPackBtn.onClick.AddListener(ClickGrowthCardBtn);
        //dailyPackBtn.onClick.AddListener(ClickDailyCardBtn);
        //missionPackBtn.onClick.AddListener(ClickMissionCardBtn);
        //dailyRewardBtn.onClick.AddListener(ClickDailyRewardBtn);
        //bagBtn.onClick.AddListener(ClickBagBtn);
        //eventBtn.onClick.AddListener(ClickEventBtn);
        //showMapBtn.onClick.AddListener(ClickShowMapBtn);
        //chapterRewardBtn.onClick.AddListener(ClickChapterRewardBtn);
        //idleRewardBtn.onClick.AddListener(ClickIdleRewardBtn);
        //playBtn.onClick.AddListener(ClickPlayButton);
        AddAllListener();
        

        shopBtn.onClick.AddListener(ClickShopBtn);
        inventoryBtn.onClick.AddListener(ClickInventoryBtn);
        battleBtn.onClick.AddListener(ClickBattleBtn);
        specialModeBtn.onClick.AddListener(ClickSpecialModeBtn);
        talentTreeBtn.onClick.AddListener(ClickTalentTreeBtn);
        settingBtn.onClick.AddListener(OnClickSetting);
        energyButton.onClick.AddListener(OnClickEnergyBtn);

        _maps = MapManager.Instance.GetMaps();

        ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(this.mapSelected - 1));

        SetMapPlay(mapSelected);
        SetWaveCompletedText(mapSelected);

        expItem = GameDatabase.Instance.expItem;
        energyItem = GameDatabase.Instance.energyItem;
        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;

        SetGoldText();
        SetGemText();
        SetEnergyText();

        textEnergyStart.text = $"x{energySO.energyPerPlay}";
        textEnergyReduce.text = $"-{energySO.energyPerPlay}";

        ShowVisualLevelPlayer();
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.Home);

        //SetEnergyStart();
        UpdateStartEnergy();
        unitTime = energySO.recoverTimeEnergy * 60f;

        LoadDataChapterReward();
        CheckForRateRequest();
        CheckShowStarterPack();
    }

    private void Update()
    {

        if (!isRecoverEnergy || energyVariable.Value >= energySO.maxEnergy) return;

        timeToFullEnergy -= Time.deltaTime;
        timeToRecoverEnergy = timeToFullEnergy - (energySO.maxEnergy - energyVariable.Value - 1) * unitTime;
        if (timeToFullEnergy <= (energySO.maxEnergy - energyVariable.Value - 1) * unitTime)
        {
            playerDataVariable.AddEnergy(1);
        }
        if (timeToFullEnergy <= 0f)
        {
            timeCoolDown.text = "00:00:00";
            isRecoverEnergy = false;
            return;
        }
        timeCoolDown.text = TimeSpan.FromSeconds(timeToFullEnergy).ToString("hh\\:mm\\:ss");
    }

    private void CheckShowStarterPack()
    {
        bool isShow = playerDataVariable.Value.StarterPackDataSave.IsShowStarerPack();
        if(isShow)
        {
            starterPackBtn.gameObject.SetActive(true);
            if(GameServiceManager.Instance.hasEnteredHomeFirstTime)
            {
                // Invoke(nameof(ClickStarterPack), 1f);
                ClickStarterPack();
                GameServiceManager.Instance.hasEnteredHomeFirstTime = false;

            }
        }   
        else
        {
            starterPackBtn.gameObject.SetActive(false);
        }    
    }    

    private void ClickTalentTreeBtn()
    {
        //ShowComingSoon();
        //return;
        SetCanvasGroupVisibility(false);

        if (curScreenChangeButton == talentTreeScreenChange) return;
        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        curScreenChangeButton.ShowText(false);

        talentTreeScreenChange.ZoomInIcon();
        talentTreeScreenChange.ShowLeft(true);
        talentTreeScreenChange.ShowRight(false);
        talentTreeScreenChange.ShowText(true);

        curScreenChangeButton = talentTreeScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.talentTreeSlide);

    }

    private void ClickSpecialModeBtn()
    {
        ShowComingSoon();
        return;

        SetCanvasGroupVisibility(false);

        if (curScreenChangeButton == specialModeScreenChange) return;
        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        curScreenChangeButton.ShowText(false);

        specialModeScreenChange.ZoomInIcon();
        specialModeScreenChange.ShowLeft(true);
        specialModeScreenChange.ShowRight(true);
        specialModeScreenChange.ShowText(true);

        curScreenChangeButton = specialModeScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.specialModelSlide);

    }

    private void ClickBattleBtn()
    {
        SetCanvasGroupVisibility(true);

        if (curScreenChangeButton == battleScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        curScreenChangeButton.ShowText(false);

        battleScreenChange.ZoomInIcon();
        battleScreenChange.ShowLeft(true);
        battleScreenChange.ShowRight(true);
        battleScreenChange.ShowText(true);

        curScreenChangeButton = battleScreenChange;

        HomeCanVas.Instance.SelectPopupBase();

    }

    private void ClickInventoryBtn()
    {
        // ShowComingSoon();
        // return;

        SetCanvasGroupVisibility(false);

        if (curScreenChangeButton == inventoryScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        curScreenChangeButton.ShowText(false);

        inventoryScreenChange.ZoomInIcon();
        inventoryScreenChange.ShowLeft(true);
        inventoryScreenChange.ShowRight(true);
        inventoryScreenChange.ShowText(true);

        curScreenChangeButton = inventoryScreenChange;


        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.inventorySlide);

    }

    private void ClickShopBtn()
    {
        //ShowComingSoon();
        //return;

        SetCanvasGroupVisibility(false);

        if (curScreenChangeButton == shopScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        curScreenChangeButton.ShowText(false);

        shopScreenChange.ZoomInIcon();
        shopScreenChange.ShowLeft(false);
        shopScreenChange.ShowRight(true);
        shopScreenChange.ShowText(true);

        curScreenChangeButton = shopScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.shopSlide);
    }

    private void OnEnable()
    {
        //homeUIAddress.Value
    }

    public void ShowVisualLevelPlayer()
    {
        int level = currency.playerLevel;
        int expCur = inventory.GetQuantity(expItem);
        
        if (expCur >= levelRewardConfigVariable.Value.levelRewardSlots[level].expTotal)
        {
            var rewardSlot = levelRewardConfigVariable.Value.levelRewardSlots.LastOrDefault(x=>x.expTotal <=  expCur);
            level = rewardSlot.level;
        }
        levelText.text = levelText.text = $"Lv.{level}";
        if (level > 0)
        {
            fillImageLevel.fillAmount = (expCur - levelRewardConfigVariable.Value.levelRewardSlots[level - 1].expTotal) * 1.0f / levelRewardConfigVariable.Value.levelRewardSlots[level].exp;
        }
        else
        {
            fillImageLevel.fillAmount = expCur * 1.0f / levelRewardConfigVariable.Value.levelRewardSlots[level].exp;
        }
    }
    private void ClickIdleRewardBtn()
    {
        // ShowComingSoon();
    }

    private void ClickChapterRewardBtn()
    {
        //ShowComingSoon();
        chapterRewardPanel.gameObject.SetActive(true);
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
        //if (energyAmount >= energySO.energyPerPlay)
        if (energyVariable.Value >= energySO.energyPerPlay)
        {
            //energyAmount -= energySO.energyPerPlay;
            //inventory.RemoveItem(energyItem,energySO.energyPerPlay);
            energyText.text = $"{energyVariable.Value - energySO.energyPerPlay}/{energySO.maxEnergy}";
            rectFlyEnergy.gameObject.SetActive(true);
            playBtn.interactable = false;
            FlyReduceEnergy();
            RefreshPlaneData();
        }
        else
        {
            string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Not_Enough_Energy");
            NotiPanel.instance.SpawnNoti(content);
            OnClickEnergyBtn();
        }

        dataSaveMap.mapCurrent = mapSelected;

    }
    private void ClickStarterPack()
    {
        if(starterPackPanel)
        {
            starterPackPanel.SetActive(true);
        }
    }
    public void RefreshPlaneData()
    {
        var newdata = new PlaneData();
        newdata.statSo = planeDataVariable.Value.statSo;
        planeDataVariable.Value = newdata;
    }
    private IEnumerator LoadAsyncGamePlay()
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(GameConst.GAMEPLAY);
        asyncOperation.allowSceneActivation = false;

        while (!asyncOperation.isDone)
        {
            // Khi tải xong, cho phép cảnh được kích hoạt
            if (asyncOperation.progress >= 0.9f)
            {
                asyncOperation.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    public static bool IsPlaying = false;
    public void PlayGame()
    {
        eventCommandShowBlockInput?.Raise();
        eventShowLoadingScreen?.Raise();
        Debug.Log("Game playing");
        IsPlaying = true;
        //SceneManager.LoadScene(GameConst.GAMEPLAY);
        StartCoroutine(LoadAsyncGamePlay());
    }

    private void AddAllListener()
    {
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
        starterPackBtn.onClick.AddListener(ClickStarterPack);
    }    

    private void RemoveAllListener()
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
        starterPackBtn.onClick.RemoveListener(ClickStarterPack);


    }
    private void OnDestroy()
    {
        //battlePassBtn.onClick.RemoveListener(ClickBattlePassBtn);
        //packCardBtn.onClick.RemoveListener(ClickPackCardBtn);
        //growthPackBtn.onClick.RemoveListener(ClickGrowthCardBtn);
        //dailyPackBtn.onClick.RemoveListener(ClickDailyCardBtn);
        //missionPackBtn.onClick.RemoveListener(ClickMissionCardBtn);
        //dailyRewardBtn.onClick.RemoveListener(ClickDailyRewardBtn);
        //bagBtn.onClick.RemoveListener(ClickBagBtn);
        //eventBtn.onClick.RemoveListener(ClickEventBtn);
        //showMapBtn.onClick.RemoveListener(ClickShowMapBtn);
        //chapterRewardBtn.onClick.RemoveListener(ClickChapterRewardBtn);
        //idleRewardBtn.onClick.RemoveListener(ClickIdleRewardBtn);
        //playBtn.onClick.RemoveListener(ClickPlayButton);

        //shopBtn.onClick.RemoveListener(ClickShopBtn);
        //inventoryBtn.onClick.RemoveListener(ClickInventoryBtn);
        //battleBtn.onClick.RemoveListener(ClickBattleBtn);
        //specialModeBtn.onClick.RemoveListener(ClickSpecialModeBtn);
        //talentTreeBtn.onClick.RemoveListener(ClickTalentTreeBtn);
        //energyButton.onClick.RemoveListener(OnClickEnergyBtn);

        RemoveAllListener();
    }

    #region EnergyGroup
    private String StringDateTime(DateTime dateTime)
    {
        DateTime newTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
        string timeString = newTime.ToString(CultureInfo.InvariantCulture);
        return timeString;
    }
    private String StringTimeNow()
    {
        DateTime timeNow = WorldTimeAPI.Instance.GetTimeNow();
        return StringDateTime(timeNow);
    }

    private void UpdateStartEnergy()
    {
        DateTime now = WorldTimeAPI.Instance.GetTimeNow();
        if(WorldTimeAPI.Instance.TimeSince1970(new DateTime(now.Year,now.Month,now.Day,0,0,0)) > playerDataVariable.Value.energyMemoryTime)
        {
            ResetRemainGemAds();
            //Sang ngay moi thi Reset
        }    
        long deltaTime = WorldTimeAPI.Instance.TimeSince1970(now) - playerDataVariable.Value.energyMemoryTime;

        if (energyVariable.Value >= energySO.maxEnergy)
        {
            //Khong can xu ly hien thi
            timeToFullEnergy = 0f;
            isRecoverEnergy = false;
            timeCoolDown.text = "00:00:00";

        }
        else
        {
            int addEnergy = (int)(deltaTime * 1f / (energySO.recoverTimeEnergy * 60f));
            int distanceToMaxEnergy = energySO.maxEnergy - energyVariable.Value;
            if(addEnergy >= distanceToMaxEnergy)
            {
                //khong can xu ly hien thi
                timeToFullEnergy = 0f;
                playerDataVariable.AddEnergy(distanceToMaxEnergy);
                isRecoverEnergy = false;
                timeCoolDown.text = "00:00:00";

            }
            else
            {
                timeToFullEnergy = (energySO.maxEnergy - energyVariable.Value) * energySO.recoverTimeEnergy * 60f - deltaTime;
                playerDataVariable.AddEnergy(addEnergy);
                isRecoverEnergy = true;
                //xu ly hien thi
                //StartCoroutine
            }
            playerDataVariable.Raise();

        }
        SetEnergyText();
    }    
    public void SetEnergyText()
    {
        energyText.text = $"{energyVariable.Value}/{energySO.maxEnergy}";
    }
    private void ResetRemainGemAds()
    {
        currency.remainGemEnergy = energySO.maxRemainGemEnergy;
        currency.remainAdsEnergy = energySO.maxRemainAdsEnergy;
        DataManager.Instance.SaveData();
    }

    #endregion
    private void OnClickSetting()
    {
        settingPopup.show();
    }
    private void OnClickEnergyBtn()
    {
        energyPopup.show();
    }
    public void SetCurrentMap(int currentMap)
    {
        if (currentMap > allMap)
        {
            currentMap = allMap;
        }
        if (listSkeDataMap == null || listSkeDataMap.spritesMap.Count <= 0)
        {
            Debug.LogError("Chua co List Sprite map");
            return;
        }
        this.mapSelected = currentMap;
        dataSaveMap.mapCurrent = this.mapSelected;
        DataManager.Instance.SaveData();
        ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(this.mapSelected - 1));
        int curMapId = _maps.maps[this.mapSelected - 1].id;

        MapManager.Instance.SetCurMap(curMapId);
    }

    public void SetTermNameMap(int mapIndex)
    {
        string name = I2.Loc.LocalizationManager.GetTranslation(GameConst.MAP_NAME + mapIndex);
        chapterName.text = $"{mapIndex}.{name}";
    }

    public void SetGoldText()
    {
        goldText.text = $"{StringUtils.convertMoneyAndAddText(goldVariable.Value)}";
    }
    public void SetGemText()
    {
        gemText.text = $"{StringUtils.convertMoneyAndAddText(gemVariable.Value)}";
    }


    public void SetMapPlay(int index)
    {
        if (index > allMap)
        {
            index = allMap;
        }
        Debug.Log("MapSelected =" + index);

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

    private void FlyReduceEnergy()
    {
        IsPlaying = true;
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.Append(rectFlyEnergy.DOAnchorPosY(110, 1f));
        sequence.AppendInterval(0.5f);
        sequence.AppendCallback(() =>
        {
            PlayGame();
        });
        sequence.Play();

    }

    public void AddEnergy(int energy)
    {
        inventory.AddItem(energyItem, energy);
        planeDataVariable.Raise();
        energyAmount += energy;
        currency.energyPoint = energyAmount;
        DataManager.Instance.SaveData();
        SetEnergyText();
        timeToFullEnergy -= energy * energySO.recoverTimeEnergy * 60f;
        if (energyAmount >= energySO.maxEnergy)
        {
            isRecoverEnergy = false;
            timeCoolDown.text = "00:00:00";
            timeToFullEnergy = 0;
            currency.lastTimeIncreaseEnergy = StringTimeNow();
        }
    }


    public void SetWaveCompletedText(int map)
    {
        int wavesCount = listMapData[map - 1].waveIds.Count;
        string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Home_Wave_Completed");
        if (map < dataSaveMap.mapUnlocked)
        {
            wavesCompletedText.text = $"{content} {wavesCount}/{wavesCount}";
        }
        else if (map == dataSaveMap.mapUnlocked)
        {
            wavesCompletedText.text = $"{content} {dataSaveMap.wavePassed}/{wavesCount}";
        }
    }

    private void CheckForRateRequest()
    {
#if !UNITY_EDITOR

        //if (DataPlayer.alldata.firstWin && DataPlayer.alldata.hasRequestedRate == false && !GameDatabase.Instance.cheatSO.disableRate)
        if (DataPlayer.alldata.firstWin && DataPlayer.alldata.hasRequestedRate == false && !GameDatabase.Instance.gameSettingSO.disableRate)
        {
            RateManager.instance.RequestReview();
            DataPlayer.alldata.hasRequestedRate = true;
            DataPlayer.SaveData();
        }
#endif
    }
    public void ShowSupplyBoxPanel(bool isEpic, SlotInventory slot = null)
    {
        supplyBoxPanel.ShowSupplyBox(isEpic, slot);
    }
    private void LoadDataChapterReward()
    {
        chapterRewardConfigVariable?.LoadData();
        CheckShowNotiChapterReward();
    }
    public void CheckShowNotiChapterReward()
    {
        if (chapterRewardConfigVariable == null) return;
        ChapterRewardSave saveProcess = chapterRewardConfigVariable.saveDataProcess;
        if (saveProcess.lastClaimedIndex < saveProcess.lastClaimableIndex)
        {
            //Show noti
            notiChapterReward.SetActive(true);
        }
        else
        {
            //Hide noti
            notiChapterReward.SetActive(false);
        }
    }

    private void SetCanvasGroupVisibility(bool isVisible)
    {
        canvasGroup.alpha = isVisible ? 1f : 0f;
        canvasGroup.blocksRaycasts = isVisible;
        canvasGroup.interactable = isVisible;

        if(isVisible)
        {
            AddAllListener();
        }    
        else
        {
            RemoveAllListener();
        }    

    }
}
