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
using Spine.Unity;
using Spine;
using com.ootii.Messages;
using AudioManager;
using SpaceShip.Audio;
using MoreMountains.Tools;
using System.Globalization;
using SpaceShip.SDK;
using SpaceShip.SO_Data;
using EazyEngine.UI;
using static BansheeGz.BGDatabase.BGSyncNameMapConfig;
using SpaceShip.UI;
using SpaceShip.Equipment;
using SpaceShip.BG_Database;

public class HomeView : MonoBehaviour
{
    public static HomeView Instance { get; private set; }

    [SerializeField] TextMeshProUGUI timeCoolDown;
    [SerializeField] TextMeshProUGUI chapterName, levelText;
    [SerializeField] TextMeshProUGUI goldText, gemText, energyText, textEnergyStart, textEnergyReduce;
    [SerializeField] TextMeshProUGUI wavesCompletedText;
    [SerializeField] Button settingBtn;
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
    [SerializeField] UIElement energyPopup,settingPopup;
    [SerializeField] RectTransform rectFlyEnergy;
    [SerializeField] ChapterRewardConfigVariable chapterRewardConfigVariable;
    [SerializeField] GameObject notiChapterReward;
    List<MapData> listMapData = new List<MapData>();

    float unitTime;
    int energyToFull;
    public float timeToRecoverEnergy { get; private set; }
    public EnergySO energySO;
    public PlaneDataVariable planeDataVariable;

    private Inventory inventory;
    private BaseItem goldItem, expItem;
    private ScreenChangeButton shopScreenChange, inventoryScreenChange, battleScreenChange, specialModeScreenChange, talentTreeScreenChange, curScreenChangeButton;

    public int mapSelected { get; set; }//map hien tai ,se choi
    private int mapUnlocked;//map da unlock
    private int playerLevel;
    private int expCur;
    private int expNeed;
    private int allMap;

    private DataCurrency currency;
    private DataSaveMap dataSaveMap;
    private Maps _maps;

    private DateTime lastTimeIncreaseEnergy;
    private float timeToFullEnergy;
    private bool isRecoverEnergy = false;
    public bool IsRecoverEnergy => isRecoverEnergy;

    [HideInInspector] public float goldAmount;
    [HideInInspector] public int gemAmount;
    [HideInInspector] public int energyAmount;

    [SerializeField] LongVariable goldVariable, gemVariable;
    [SerializeField] IntVariable energyVariable;

    private void Awake()
    {
        Instance = this;

        currency = DataManager.Instance.currency;
        dataSaveMap = DataManager.Instance.map;

        allMap = MapManager.Instance.NumberMap;
        listMapData = MapManager.Instance.GetMaps().maps;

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
        Debug.Log(mapUnlocked + "mapunlocked");

        mapSelected = mapUnlocked > allMap ? allMap : mapUnlocked;
        SetTermNameMap(mapSelected);
        Time.timeScale = 1f;

        shopScreenChange = shopBtn.gameObject.GetComponent<ScreenChangeButton>();
        inventoryScreenChange = inventoryBtn.gameObject.GetComponent<ScreenChangeButton>();
        battleScreenChange = battleBtn.gameObject.GetComponent<ScreenChangeButton>();
        specialModeScreenChange = specialModeBtn.gameObject.GetComponent<ScreenChangeButton>();
        talentTreeScreenChange = talentTreeBtn.gameObject.GetComponent<ScreenChangeButton>();

        goldAmount = currency.goldNumber;
        gemAmount = currency.gem;
        playerLevel = currency.playerLevel;
        expCur = currency.expCurrent;
        energyAmount = currency.energyPoint;

        if (playerLevel < GameDatabase.Instance.upgradeLevelConfig.listLevelUpgrade.Count)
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
        MMEventManager.TriggerEvent(new LoadNewSceneEvent());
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
        energyButton.onClick.AddListener(OnClickEnergyBtn);
        _maps = MapManager.Instance.GetMaps();

        ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(this.mapSelected - 1));

        SetMapPlay(mapSelected);
        SetWaveCompletedText(mapSelected);

        goldItem = GameDatabase.Instance.goldItem;
        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;

        SetGoldText();
        SetGemText();
        SetEnergyText();
        SetVisualLevel(playerLevel);

        textEnergyStart.text = $"x{energySO.energyPerPlay}";
        textEnergyReduce.text = $"-{energySO.energyPerPlay}";

        if (expCur >= expNeed)
        {
            expCur -= expNeed;
            playerLevel++;

            currency.playerLevel = playerLevel;
            currency.expCurrent = expCur;
            DataManager.Instance.SaveData();
            SetVisualLevel(playerLevel);
        }
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.Home);

        SetEnergyStart();
        unitTime = energySO.recoverTimeEnergy * 60f;

        LoadDataChapterReward();
        CheckForRateRequest();
    }

    private void Update()
    {

        if (!isRecoverEnergy) return;

        timeToFullEnergy -= Time.deltaTime;
        timeToRecoverEnergy = timeToFullEnergy - (energyToFull - 1) * unitTime;
        if (timeToFullEnergy <= (energyToFull - 1) * unitTime)
        {
            energyAmount++;
            energyToFull--;
            currency.lastTimeIncreaseEnergy = StringTimeNow();
            SetEnergyText();
        }
        if (timeToFullEnergy <= 0f)
        {
            timeCoolDown.text = "00:00:00";
            isRecoverEnergy = false;
            if (energyAmount < energySO.maxEnergy)
            {
                energyAmount = energySO.maxEnergy;
            }
            SetEnergyText();
            energyPanel.GetComponent<BuyEnergyPanel>().SetTextEnergy();
            return;
        }
        timeCoolDown.text = TimeSpan.FromSeconds(timeToFullEnergy).ToString("hh\\:mm\\:ss");
    }

    private void ClickTalentTreeBtn()
    {
        //ShowComingSoon();
        //return;

        if (curScreenChangeButton == talentTreeScreenChange) return;
        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        talentTreeScreenChange.ZoomInIcon();
        talentTreeScreenChange.ShowLeft(true);
        talentTreeScreenChange.ShowRight(false);

        curScreenChangeButton = talentTreeScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.talentTreeSlide);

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

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.specialModelSlide);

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
        // ShowComingSoon();
        // return;

        if (curScreenChangeButton == inventoryScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        inventoryScreenChange.ZoomInIcon();
        inventoryScreenChange.ShowLeft(true);
        inventoryScreenChange.ShowRight(true);

        curScreenChangeButton = inventoryScreenChange;


        //HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.InventoryPanel);
        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.inventorySlide);

    }

    private void ClickShopBtn()
    {
        //ShowComingSoon();
        //return;

        if (curScreenChangeButton == shopScreenChange) return;

        curScreenChangeButton.ZoomOutIcon();
        curScreenChangeButton.ShowLeft(false);
        curScreenChangeButton.ShowRight(false);
        shopScreenChange.ZoomInIcon();
        shopScreenChange.ShowLeft(false);
        shopScreenChange.ShowRight(true);

        curScreenChangeButton = shopScreenChange;

        HomeCanVas.Instance.SelectPopupBase(HomeCanVas.Instance.shopSlide);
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
        fillImageLevel.fillAmount = 1.0f * expCur / expNeed;
    }
    private void ClickIdleRewardBtn()
    {
        ShowComingSoon();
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
        if (energyAmount >= energySO.energyPerPlay)
        {
            //energyAmount -= energySO.energyPerPlay;
            energyText.text = $"{energyAmount - energySO.energyPerPlay}/{energySO.maxEnergy}";

            rectFlyEnergy.gameObject.SetActive(true);
            playBtn.interactable = false;
            FlyReduceEnergy();
            RefreshPlaneData();
        }
        else
        {
            string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Not_Enough_Energy");
            NotiPanel.instance.SpawnNoti(content);
        }

        dataSaveMap.mapCurrent = mapSelected;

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
    public void PlayGame()
    {
        eventCommandShowBlockInput?.Raise();
        eventShowLoadingScreen?.Raise();
        //SceneManager.LoadScene(GameConst.GAMEPLAY);
        StartCoroutine(LoadAsyncGamePlay());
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

        SaveLastTime();
    }
    private void SaveLastTime()
    {
        if (energyAmount - energySO.energyPerPlay >= energySO.maxEnergy)
        {
            currency.lastTimeIncreaseEnergy = StringTimeNow();
        }
        currency.energyPoint = energyAmount;
        DataManager.Instance.SaveData();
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
    private DateTime GetLastTimeIncreaseEnergy()
    {
        string timeString = currency.lastTimeIncreaseEnergy;
        DateTime lastTime = DateTime.Parse(timeString, CultureInfo.InvariantCulture);
        return lastTime;
    }
    private void SetEnergyStart()
    {
        lastTimeIncreaseEnergy = GetLastTimeIncreaseEnergy();
        DateTime timeNow = WorldTimeAPI.Instance.GetTimeNow();
        TimeSpan durationTime = timeNow - lastTimeIncreaseEnergy;
        if (new DateTime(timeNow.Year, timeNow.Month, timeNow.Day, 0, 0, 0) > lastTimeIncreaseEnergy)
        {
            ResetRemainGemAds();
        }
        float timeOffDuration = (float)durationTime.TotalSeconds;


        if (energyAmount >= energySO.maxEnergy)
        {
            timeToFullEnergy = 0;
            currency.lastTimeIncreaseEnergy = StringTimeNow();
            isRecoverEnergy = false;
        }
        else
        {
            int numberEnergyIncrease = (int)Math.Floor(timeOffDuration / (energySO.recoverTimeEnergy * 60f));
            if (energyAmount + numberEnergyIncrease >= energySO.maxEnergy)
            {
                energyAmount = energySO.maxEnergy;
                timeToFullEnergy = 0;
                currency.lastTimeIncreaseEnergy = StringTimeNow();
                isRecoverEnergy = false;
            }
            else
            {
                timeToFullEnergy = (energySO.maxEnergy - energyAmount) * energySO.recoverTimeEnergy * 60f - timeOffDuration;
                energyAmount += numberEnergyIncrease;
                TimeSpan newTimeSpan = TimeSpan.FromSeconds(numberEnergyIncrease * energySO.recoverTimeEnergy * 60f);
                currency.lastTimeIncreaseEnergy = StringDateTime(lastTimeIncreaseEnergy + newTimeSpan);
                isRecoverEnergy = true;
            }
        }
        energyToFull = energySO.maxEnergy - energyAmount;
        SetEnergyText();
    }
    public void SetEnergyText()
    {
        energyText.text = $"{energyAmount}/{energySO.maxEnergy}";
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
        //int quantity = inventory.GetQuantity(goldItem);
        //goldText.text = $"{quantity}";
        goldText.text = $"{goldVariable.Value}";
    }
    public void SetGemText()
    {
        //gemText.text = $"{gemAmount}";
        gemText.text = $"{gemVariable.Value}";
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

        if (DataPlayer.alldata.firstWin && DataPlayer.alldata.hasRequestedRate == false && !GameDatabase.Instance.cheatSO.disableRate)
        {
            RateManager.instance.RequestReview();
            DataPlayer.alldata.hasRequestedRate = true;
            DataPlayer.SaveData();
        }
#endif
    }
    public void ShowSupplyBoxPanel(bool isEpic, SlotInventory slot  = null)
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
        if(saveProcess.lastClaimedIndex < saveProcess.lastClaimableIndex)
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
}
