using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using AppsFlyerSDK;
using BansheeGz.BGDatabase;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SdkService.Components.Tracking;
using SdkService.Runtime;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using UnityEngine;

namespace SpaceShip.Tracking
{
    public class Game02Tracking : MonoBehaviour
        , MMEventListener<ResumePopupShowEvent>
        , MMEventListener<ResumePopupSelectEvent>
        , MMEventListener<ShowAbilityOptionsEvent>
        , MMEventListener<StartPlayEvent>
        , MMEventListener<GameManagerDisabledEvent>
        , MMEventListener<SelectedAbilitiesEvent>
        , MMEventListener<SelectAbilityEvoEvent>
        , MMEventListener<AbilitySupremeShowEvent>
        , MMEventListener<StartWave>
        , MMEventListener<PlayerDamagedEvent>
        , MMEventListener<ResultWinEvent>
        , MMEventListener<ResultLoseEvent>
        , MMEventListener<WaveClearEvent>
        , MMEventListener<LoadResumeDoneEvent>
        , MMEventListener<FirstWinMapEvent>
        , MMEventListener<AdImpressionEvent>
        , MMEventListener<InfoCharacterChanged>
        , MMEventListener<AccountLevelUpEvent>
        , MMEventListener<TrackingCommandSendData>
        , MMEventListener<PlaneStartFight>
        , MMEventListener<ReRollCardEvent>
        , MMEventListener<PressSelectCardEventData>
    {
        public struct EVENT_NAME
        {
            public const string RESUME_SELECT = "RESUME_SELECT";
            public const string RESUME_SHOW = "RESUME_SHOW";
            public const string ABILITY_SHOW = "ABILITY_SHOW";
            public const string ABILITY_SELECT = "ABILITY_SELECT";
            public const string ABILITY_SUPREME_SELECT = "ABILITY_SUPREME_SELECT";
            public const string ABILITY_EVO_SELECT = "ABILITY_EVO_SELECT";
            public const string ABILITY_SUPREME_SHOW = "ABILITY_SUPREME_SHOW";
            public const string WAVE_START = "wave_start";
            public const string WAVE_END = "wave_end";
            public const string HP_LOST = "LOST_HP";
            public const string GAME_WIN = "GAME_WIN";
            public const string GAME_LOSE = "GAME_LOSE";
            public const string WAVE_COMPLETED = "WAVE_COMPLETED";
            public const string PRESS_HOME_BTN = "PRESS_HOME_BTN";
            public const string MAP_START = "map_start";
            public const string MAP_END = "map_end";
            public const string BUY_RESOURCE = "buy_resource";
            public const string EARN_RESOURCE = "earn_resource";
            public const string SPENT_RESOURCE = "spent_resource";
        }

        public struct EVENT_PARAM
        {
            public const string ADS_LOCATION = "location";
            public const string MAP = "map";
            public const string MAP_ID = "map_id";
            public const string WAVE_ID = "wave_id";
            public const string HP_RATE = "hp_ratio";
            public const string TIME = "time";
            public const string SKILL_SET = "skillSet";
            public const string ENEMY = "enemy";
            public const string ABILITY_ID = "abilityId";
            public const string ABILITY_NAME = "abilityName";
            public const string ABILITY_LEVEL = "abiLevel";
            public const string UPGRADE_ID = "upgradeId";
            public const string RESUME_CONTINUE = "continue";
            public const string ABILITY_ACTIVE_ID = "ability_active_id";
            public const string ABILITY_ACTIVE_LEVEL = "ability_active_level";
            public const string ABILITY_PASSIVE_ID = "ability_passive_id";
            public const string ABILITY_PASSIVE_LEVEL = "ability_passive_level";
            public const string EQUIPMENT_ID = "equipment_id";
            public const string EQUIPMENT_LEVEL = "equipment_level";
            public const string POWER = "power";
            public const string HP = "hp";
            public const string STAGE_ID = "stage_id";
            public const string WIN = "win";
            public const string REROLL = "reroll_card";
            public const string ABILITY_ID_SHOW = "abilityId_show";
            public const string ABILITY_ID_SELECT = "abilityId_select";
            public const string NAME = "btn_Name";
            public const string ITEM_CATEGORY = "item_category";
            public const string ITEM_ID = "item_id";
            public const string SOURCE_ID = "source_id";
            public const string RESOURCE_VALUE = "value";
            public const string REMAINING_VALUE = "remaining_value";
            public const string TOTAL_EARNED_VALUE = "total_value";
            public const string TOTAL_BOUGHT_VALUE = "total_value";
            public const string TOTAL_SPENT_VALUE = "total_value";
        }

        public struct EVENT_PARAM_VALUE
        {
            public const string BTN_BATTLE_PASS = "battlePass";
            public const string BTN_EQUIPMENT = "equipment";
            public const string BTN_SHOP = "shop";
            public const string BTN_TALENT_TREE = "talentTree";
            public const string BTN_IDLE_REWARD = "idleReward";
            public const string BTN_CHAPTER_REWARD = "chapterReward";
            public const string BTN_DAILY_MISSION = "mission";
            public const string BTN_GROWTH_FUND = "growthFund";
            public const string BTN_MONTHLY_CARD = "monthlyCard";
            public const string BTN_DAILY_REWARD = "dailyReward";
            public const string BTN_SPECIAL_MODE = "specialMode";
            public const string BTN_DAILY_PACK = "dailyPack";
            public const string BTN_BAG = "bag";
            public const string BTN_EVENT = "event";
        }


        public struct FirebasePropKey
        {
            public const string DEVICE_ID = "device_id";
            public const string CREATE_DATE = "created_timestamp";
            public const string ONLINE_TIME = "online_time";
            public const string MAX_STAGE = "max_stage";
            public const string TOTAL_ADS_VIEW = "totalAdsView";
            public const string TOTAL_ADS_REVENUE = "totalAdsRevenue";
            public const string APPSFLYER_ID = "appsflyer_id";

            public const string IAP_COUNT = "iap_count";
            public const string IAA_COUNT = "iaa_count";
            public const string IAP_REVENUE = "iap_revenue";
            public const string IAA_REVENUE = "iaa_revenue";
            public const string REMAINING_GOLD = "remaining_gold";
            public const string TOTAL_GOLD_EARN = "total_gold_earn";
            public const string REMAINING_GEM = "remaining_gem";
            public const string TOTAL_GEM_EARN = "total_gem_earn";
            public const string ACCOUNT_LEVEL = "level";
            public const string HIGHEST_POWER = "power";
            public const string HIGHEST_HP = "hp";
        }

        public struct PlayerPrefKey
        {
            public const string TOTAL_ADS_VIEW = "totalAdsView";
            public const string TOTAL_ADS_REVENUE = "totalAdsRevenue";
            public const string ONLINE_TIME = "onlineTime";
            public const string FIRST_OPEN = "firstOpen";
        }

        public static Game02Tracking Instance;

        public GameEvent eventDataReady;
        private DataTracking _dataTracking;
        private ResourceTracking _resourceTracking;
        public List<BaseItem> trackingItems;
        private HashSet<BaseItem> _trackingItemsSet;
        public List<ItemsAndCategory> trackingItemsAndCategory = new();


        [Button]
        private void LoadItemsInCategoryToTrackingItem()
        {
            if (trackingItems == null)
            {
                trackingItems = new List<BaseItem>();
            }

            foreach (var c in trackingItemsAndCategory)
            {
                trackingItems.AddRange(c.items);
            }
        }

        private DataTracking DataTracking
        {
            get
            {
                if (_dataTracking == null)
                {
                    _dataTracking = DataPlayer.alldata.DataTracking;
                }

                return _dataTracking;
            }
        }

        private ResourceTracking ResourceTracking
        {
            get
            {
                if (_resourceTracking == null)
                {
                    _resourceTracking = DataPlayer.resourceTracking;
                }

                return _resourceTracking;
            }
        }


        private float _trackingPlayTime;

        private void Awake()
        {
            Instance = this;
            TrackingService.OnBeforeLog += BeforeLogEvent;
            _dataTracking = DataPlayer.alldata.DataTracking;

            StartCoroutine(StartSetProp());
            StartCoroutine(WaitMaxStageInfo());
            eventDataReady.AddListener(OnDataReady);

            foreach (var i in trackingItems)
            {
                if (_trackingItemsSet == null)
                {
                    _trackingItemsSet = new HashSet<BaseItem>();
                }

                _trackingItemsSet.Add(i);
            }

            foreach (var trackingItem in trackingItemsAndCategory)
            {
                trackingItem?.BuildItemsSet();
            }
        }

        private void OnDataReady()
        {
            eventDataReady.RemoveListener(OnDataReady);
            Inventory.onInventoryChangeEvent -= OnInventoryChanged;
            Inventory.onInventoryChangeEvent += OnInventoryChanged;
        }

        private void OnInventoryChanged(BehaviorInventoryEvent info)
        {
            if (info.inventory == GameDatabase.Instance.playerDataVariable.Value.inventory)
            {
                if (_trackingItemsSet.Contains(info.currentSlot.GetItem()))
                {
                    ProcessTracking(info);
                }

                if (info.currentSlot.GetItem() == GameDatabase.Instance.goldItem)
                {
                    DataTracking.remainingGold = info.currentSlot.quantity;
                    if (info.currentSlot.quantity > info.previousQuantity)
                    {
                        DataTracking.totalGoldEarn += info.currentSlot.quantity - info.previousQuantity;
                    }

                    DataPlayer.SaveData();
                }
                else if (info.currentSlot.GetItem() == GameDatabase.Instance.gemItem)
                {
                    DataTracking.remainingGem = info.currentSlot.quantity;
                    if (info.currentSlot.quantity > info.previousQuantity)
                    {
                        DataTracking.totalGemEarn += info.currentSlot.quantity - info.previousQuantity;
                    }

                    DataPlayer.SaveData();
                }
            }
        }

        private void ProcessTracking(BehaviorInventoryEvent info)
        {
            if (info.previousQuantity != info.currentSlot.quantity)
            {
                var dif = info.currentSlot.quantity - info.previousQuantity;
                var category = FindCategoryItem(info.currentSlot.GetItem());
                //quantity changed
                if (dif > 0)
                {
                    //increase
                    if (GameGlobalManager.IapAction)
                    {
                        ResourceTracking.AddTotalBought(info.currentSlot.GetItem(), dif);
                        //buy
                        LogEvent(EVENT_NAME.BUY_RESOURCE, new Dictionary<string, string>()
                        {
                            { EVENT_PARAM.ITEM_CATEGORY, category },
                            { EVENT_PARAM.ITEM_ID, info.currentSlot.GetItem().ID },
                            { EVENT_PARAM.SOURCE_ID, GameGlobalManager.ActionLocation },
                            { EVENT_PARAM.RESOURCE_VALUE, Mathf.Abs(dif).ToString() },
                            { EVENT_PARAM.REMAINING_VALUE, info.currentSlot.quantity.ToString() },
                            {
                                EVENT_PARAM.TOTAL_BOUGHT_VALUE,
                                ResourceTracking.GetTotalBought(info.currentSlot.GetItem())
                            }
                        });
                    }
                    else
                    {
                        //earn
                        ResourceTracking.AddTotalEarn(info.currentSlot.GetItem(), dif);
                        LogEvent(EVENT_NAME.BUY_RESOURCE, new Dictionary<string, string>()
                        {
                            { EVENT_PARAM.ITEM_CATEGORY, category },
                            { EVENT_PARAM.ITEM_ID, info.currentSlot.GetItem().ID },
                            { EVENT_PARAM.SOURCE_ID, GameGlobalManager.ActionLocation },
                            { EVENT_PARAM.RESOURCE_VALUE, Mathf.Abs(dif).ToString() },
                            { EVENT_PARAM.REMAINING_VALUE, info.currentSlot.quantity.ToString() },
                            {
                                EVENT_PARAM.TOTAL_BOUGHT_VALUE,
                                ResourceTracking.GetTotalEarn(info.currentSlot.GetItem())
                            }
                        });
                    }
                }
                else
                {
                    //decrease
                    //spent
                    ResourceTracking.AddTotalSpent(info.currentSlot.GetItem(), dif);
                    LogEvent(EVENT_NAME.BUY_RESOURCE, new Dictionary<string, string>()
                    {
                        { EVENT_PARAM.ITEM_CATEGORY, category },
                        { EVENT_PARAM.ITEM_ID, info.currentSlot.GetItem().ID },
                        { EVENT_PARAM.SOURCE_ID, GameGlobalManager.ActionLocation },
                        { EVENT_PARAM.RESOURCE_VALUE, Mathf.Abs(dif).ToString() },
                        { EVENT_PARAM.REMAINING_VALUE, info.currentSlot.quantity.ToString() },
                        {
                            EVENT_PARAM.TOTAL_BOUGHT_VALUE,
                            ResourceTracking.GetTotalSpent(info.currentSlot.GetItem())
                        }
                    });
                }

                if (!delaySaveResourceTracking)
                {
                    delaySaveResourceTracking = true;
                    StartCoroutine(DelaySaveResourceTracking());
                }
            }
        }

        private IEnumerator DelaySaveResourceTracking()
        {
            yield return new WaitForFixedUpdate();
            DataPlayer.SaveResourceTracking();
            delaySaveResourceTracking = false;
        }

        private bool delaySaveResourceTracking;

        private string FindCategoryItem(BaseItem getItem)
        {
            foreach (var cat in trackingItemsAndCategory)
            {
                if (cat.items.Contains(getItem))
                {
                    return cat.category;
                }
            }

            return string.Empty;
        }

        private IEnumerator StartSetProp()
        {
            yield return new WaitForEndOfFrame();
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAP_COUNT, DataTracking.iapCount.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_COUNT, TotalAdsView.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAP_REVENUE,
                DataTracking.iapRevenue.ToString(CultureInfo.InvariantCulture));
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.IAA_REVENUE, TotalAdsRevenue.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.REMAINING_GOLD,
                DataTracking.remainingGold.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.TOTAL_GOLD_EARN,
                DataTracking.totalGoldEarn.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.REMAINING_GEM, DataTracking.remainingGem.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.TOTAL_GEM_EARN,
                DataTracking.totalGemEarn.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.ACCOUNT_LEVEL, DataTracking.accountLevel.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_POWER, DataTracking.highestPower.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_HP, DataTracking.highestHp.ToString());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.DEVICE_ID, SystemInfo.deviceUniqueIdentifier);
            if (DataTracking.createDate != DateTime.MinValue)
            {
                //if value is not default then set else will be set by other flow
                MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.CREATE_DATE,
                    new DateTimeOffset(DataTracking.createDate).ToUnixTimeSeconds().ToString());
            }
        }

        private IEnumerator WaitMaxStageInfo()
        {
            yield return new WaitUntil(() => DataManager.Instance is { map: not null });
            SetPropMaxStage((DataManager.Instance.map?.GetBestMap() ?? 0).ToString());
        }

        private void BeforeLogEvent(SdkType sdkType)
        {
            if ((sdkType & SdkType.Firebase) > 0)
            {
                SetOnlineTimeFireBase();
            }
        }

        private void Start()
        {
            StartCoroutine(WaitForAppsFlyerReady());
            StartCoroutine(TrackingOnlineTime());
        }

        public float periodTrackingOnline = 60f;
        private float _lastTimeUpdate;
        private float _totalOnlineTime;

        private IEnumerator TrackingOnlineTime()
        {
            _totalOnlineTime =
                Convert.ToSingle(PlayerPrefs.GetString(PlayerPrefKey.ONLINE_TIME,
                    "0")); //read time from previous session
            _lastTimeUpdate = 0f; //remember this session update time
            float timeWaitToSend = _totalOnlineTime % periodTrackingOnline;
            float timeAdd = timeWaitToSend;
            yield return new WaitForSecondsRealtime(timeAdd);
            while (true)
            {
                SaveOnlineTime();
                // MyFirebaseManager.SetFirebaseProperty("onlineTime",_lastTime.ToString());
                yield return new WaitForSecondsRealtime(periodTrackingOnline);
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveOnlineTime();
            }
        }

        private void SetOnlineTimeFireBase()
        {
            var totalTime = _totalOnlineTime + (Time.realtimeSinceStartup - _lastTimeUpdate);
            // Debug.Log($"Online Time Set Firebase {totalTime}");

            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.ONLINE_TIME, ((int)totalTime).ToString());
        }

        private void SaveOnlineTime()
        {
            _totalOnlineTime +=
                (Time.realtimeSinceStartup - _lastTimeUpdate); //add time from last update to total online time
            _lastTimeUpdate = Time.realtimeSinceStartup; //memory time update this session
            // Debug.Log($"Online Time Save {_totalOnlineTime} / {_lastTimeUpdate}");
            PlayerPrefs.SetString(PlayerPrefKey.ONLINE_TIME, _totalOnlineTime.ToString(CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }

        private IEnumerator WaitForAppsFlyerReady()
        {
            yield return new WaitUntil(() => { return AppsFlyer.instance != null; });
            // yield return new WaitForSecondsRealtime(1f);
            StartCoroutine(CheckForFirstOpen());
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.APPSFLYER_ID, AppsFlyer.getAppsFlyerId());
        }

        private IEnumerator CheckForFirstOpen()
        {
            if (!PlayerPrefs.HasKey(PlayerPrefKey.FIRST_OPEN))
            {
                LogEvent_AF("af_first_open");
                DataTracking.createDate = WorldTimeAPI.Now;
                MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.CREATE_DATE,
                    new DateTimeOffset(DataTracking.createDate).ToUnixTimeSeconds().ToString());
                DataPlayer.SaveData();
                PlayerPrefs.SetInt(PlayerPrefKey.FIRST_OPEN, 0);
                PlayerPrefs.Save();
            }

            yield return null;
        }

        private void OnEnable()
        {
            MMEventManager.AddListener<ResumePopupShowEvent>(this);
            MMEventManager.AddListener<ResumePopupSelectEvent>(this);
            MMEventManager.AddListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.AddListener<StartPlayEvent>(this);
            MMEventManager.AddListener<GameManagerDisabledEvent>(this);
            MMEventManager.AddListener<SelectedAbilitiesEvent>(this);
            MMEventManager.AddListener<SelectAbilityEvoEvent>(this);
            MMEventManager.AddListener<AbilitySupremeShowEvent>(this);
            MMEventManager.AddListener<StartWave>(this);
            MMEventManager.AddListener<PlayerDamagedEvent>(this);
            MMEventManager.AddListener<ResultWinEvent>(this);
            MMEventManager.AddListener<ResultLoseEvent>(this);
            MMEventManager.AddListener<WaveClearEvent>(this);
            MMEventManager.AddListener<LoadResumeDoneEvent>(this);
            MMEventManager.AddListener<FirstWinMapEvent>(this);
            MMEventManager.AddListener<FirstWinMapEvent>(this);
            MMEventManager.AddListener<AdImpressionEvent>(this);
            MMEventManager.AddListener<InfoCharacterChanged>(this);
            MMEventManager.AddListener<AccountLevelUpEvent>(this);
            MMEventManager.AddListener<PlaneStartFight>(this);
            MMEventManager.AddListener<ReRollCardEvent>(this);
            MMEventManager.AddListener<PressSelectCardEventData>(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener<ResumePopupShowEvent>(this);
            MMEventManager.RemoveListener<ResumePopupSelectEvent>(this);
            MMEventManager.RemoveListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.RemoveListener<StartPlayEvent>(this);
            MMEventManager.RemoveListener<GameManagerDisabledEvent>(this);
            MMEventManager.RemoveListener<SelectedAbilitiesEvent>(this);
            MMEventManager.RemoveListener<SelectAbilityEvoEvent>(this);
            MMEventManager.RemoveListener<AbilitySupremeShowEvent>(this);
            MMEventManager.RemoveListener<StartWave>(this);
            MMEventManager.RemoveListener<PlayerDamagedEvent>(this);
            MMEventManager.RemoveListener<ResultWinEvent>(this);
            MMEventManager.RemoveListener<ResultLoseEvent>(this);
            MMEventManager.RemoveListener<WaveClearEvent>(this);
            MMEventManager.RemoveListener<LoadResumeDoneEvent>(this);
            MMEventManager.RemoveListener<FirstWinMapEvent>(this);
            MMEventManager.RemoveListener<AdImpressionEvent>(this);
            MMEventManager.RemoveListener<InfoCharacterChanged>(this);
            MMEventManager.RemoveListener<AccountLevelUpEvent>(this);
            MMEventManager.RemoveListener<PlaneStartFight>(this);
            MMEventManager.RemoveListener<ReRollCardEvent>(this);
            MMEventManager.RemoveListener<PressSelectCardEventData>(this);
        }

        public void LogEvent(string eventName, Dictionary<string, string> dictParam = null,
            SdkType sdkType = SdkType.Firebase)
        {
            // if (dictParam == null)
            // {
            //     Debug.Log($"Event name: {eventName}, Parameters: none");
            // }
            // else
            // {
            //     string parameters = string.Join(", ", dictParam.Select(x => x.Key + ": " + x.Value));
            //     Debug.Log($"Event name: {eventName}, Parameters: {parameters}");
            // }

            StartCoroutine(IELogEvent(eventName, dictParam, sdkType));
        }

        public void LogEvent_FB(string eventName, Dictionary<string, string> dictParam = null)
        {
            StartCoroutine(IELogEvent(eventName, dictParam, SdkType.Firebase));
        }

        public void LogEvent_AF(string eventName, Dictionary<string, string> dictParam = null)
        {
            StartCoroutine(IELogEvent(eventName, dictParam, SdkType.AppsFlyer));
        }

        private IEnumerator IELogEvent(string eventName, Dictionary<string, string> dictParam = null,
            SdkType sdkType = SdkType.All)
        {
            TrackingService.Instance.LogEvent(eventName, dictParam ?? new Dictionary<string, string>(), sdkType);
            yield return null;
        }

        public void OnMMEvent(ResumePopupShowEvent eventType)
        {
            LogEvent(EVENT_NAME.RESUME_SHOW);
        }

        public void CollectDataMap(Dictionary<string, string> dictData)
        {
            dictData.Add(EVENT_PARAM.MAP_ID, GetCurrentMap());
            dictData.Add(EVENT_PARAM.WAVE_ID, GetCurrentWave());
        }

        public void OnMMEvent(ResumePopupSelectEvent eventType)
        {
            /*LogEvent(EVENT_NAME.RESUME_SELECT, new Dictionary<string, string>()
            {
                { EVENT_PARAM.RESUME_CONTINUE, eventType.isContinue ? "True" : "False" }
            });*/
            LogEventWaveEnd(3);
            LogEventMapEnd(3);
        }

        private string PREF_KEY_ABI_SHOWED = "Abi_Show";
        private string PREF_KEY_ABI_SELECTED = "Abi_Select";

        private List<AbilityItem> _abilityShow;

        private List<AbilityItem> AbilityShow
        {
            get
            {
                if (_abilityShow == null)
                {
                    _abilityShow = new List<AbilityItem>();
                }

                return _abilityShow;
            }
        }

        public void OnMMEvent(ShowAbilityOptionsEvent eventType)
        {
            AbilityShow.Clear();
            AbilityShow.AddRange(eventType.selectedAbilities);
            /* foreach (var abi in eventType.selectedAbilities)
            {
                if (abilityShow.IndexOf(abi.id) < 0)
                {
                    //first show
                    LogEvent(EVENT_NAME.ABILITY_SHOW, new Dictionary<string, string>()
                    {
                        { EVENT_PARAM.ABILITY_ID, abi.id.ToString() },
                        { EVENT_PARAM.ABILITY_NAME, abi.GetNameCodeI2() },
                    });
                    abilityShow.Add(abi.id);
                    PlayerPrefs.SetString(PREF_KEY_ABI_SHOWED, String.Join(",", abilityShow.Select(x => x)));
                    PlayerPrefs.Save();
                }
            } */
        }

        public List<int> abilityShow;
        public List<int> abilitySelect;

        private bool _isPlaying = false;
        private bool _isFirstLevelUp = false;
        private bool _resumingData = false;

        public void OnMMEvent(StartPlayEvent eventType)
        {
            abilityShow = new List<int>();
            abilitySelect = new List<int>();
            if (eventType.isResume)
            {
                _resumingData = true;
                /*_resumingData = true;
                var _lastShowed = PlayerPrefs.GetString(PREF_KEY_ABI_SHOWED, "");

                foreach (var abiId in _lastShowed.Split(","))
                {
                    if (Int16.TryParse(abiId, out var abiIdInt))
                    {
                        abilityShow.Add(abiIdInt);
                    }
                }

                var _lastSelected = PlayerPrefs.GetString(PREF_KEY_ABI_SELECTED, "");

                foreach (var abiId in _lastSelected.Split(","))
                {
                    if (Int16.TryParse(abiId, out var abiIdInt))
                    {
                        abilitySelect.Add(abiIdInt);
                    }
                }*/
            }
            else
            {
                DataTracking.sessionPlayID += 1;
                DataTracking.timePlay = 0f;
                LogEvent(EVENT_NAME.MAP_START, new Dictionary<string, string>()
                {
                    { EVENT_PARAM.MAP_ID, GetCurrentMap() },
                    { EVENT_PARAM.STAGE_ID, DataTracking.sessionPlayID.ToString() },
                });
                /*PlayerPrefs.SetString(PREF_KEY_ABI_SHOWED, String.Empty);
                PlayerPrefs.SetString(PREF_KEY_ABI_SELECTED, String.Empty);
                PlayerPrefs.Save();*/
            }

            _isPlaying = true;
            _isFirstLevelUp = false;
        }

        public void OnMMEvent(GameManagerDisabledEvent eventType)
        {
            _isPlaying = false;
        }

        private bool IsStartLogGamePlay()
        {
            return !_resumingData;
        }


        public void OnMMEvent(SelectedAbilitiesEvent eventType)
        {
            if (!IsStartLogGamePlay()) return;

            /* if (!IsStartLogGamePlay()) return;
            if (!abilitySelect.Contains(eventType.abilityId))
            {
                abilitySelect.Add(eventType.abilityId);
                //first time select
                LogEvent(EVENT_NAME.ABILITY_SELECT, new Dictionary<string, string>()
                {
                    { EVENT_PARAM.ABILITY_ID, eventType.abilityId.ToString() },
                    { EVENT_PARAM.ABILITY_NAME, eventType.abiData.GetNameCodeI2() },
                });

                PlayerPrefs.SetString(PREF_KEY_ABI_SELECTED, String.Join(",", abilitySelect.Select(x => x)));
                PlayerPrefs.Save();
            } */
        }

        public void OnMMEvent(SelectAbilityEvoEvent eventType)
        {
            if (!IsStartLogGamePlay()) return;
            /* if (!IsStartLogGamePlay()) return;
            if (eventType.IsSupreme)
            {
                LogEvent(EVENT_NAME.ABILITY_SUPREME_SELECT, new Dictionary<string, string>()
                {
                    { EVENT_PARAM.ABILITY_ID, eventType.abilityId.ToString() },
                    { EVENT_PARAM.ABILITY_NAME, eventType.abiData.GetNameCodeI2() },
                });
            }
            else if (eventType.IsEvoOption)
            {
                LogEvent(EVENT_NAME.ABILITY_EVO_SELECT, new Dictionary<string, string>()
                {
                    { EVENT_PARAM.ABILITY_ID, eventType.abilityId.ToString() },
                    { EVENT_PARAM.UPGRADE_ID, eventType.upgradeId },
                    { EVENT_PARAM.ABILITY_LEVEL, eventType.level.ToString() },
                    { EVENT_PARAM.ABILITY_NAME, eventType.abiData.GetNameCodeI2() },
                });
            }
            else
            {
            } */
        }

        public void OnMMEvent(AbilitySupremeShowEvent eventType)
        {
            /* if (!IsStartLogGamePlay()) return;
            LogEvent(EVENT_NAME.ABILITY_SUPREME_SHOW, new Dictionary<string, string>()
            {
                { EVENT_PARAM.ABILITY_ID, eventType.abilityId.ToString() },
                { EVENT_PARAM.ABILITY_NAME, eventType.abiData.GetNameCodeI2() },
            }); */
        }

        public void OnMMEvent(StartWave eventType)
        {
            _trackingPlayTime = Time.time;
            UpdateCurrentHpRate();
            LogEvent(EVENT_NAME.WAVE_START, new Dictionary<string, string>()
            {
                { EVENT_PARAM.STAGE_ID, DataTracking.sessionPlayID.ToString() },
                { EVENT_PARAM.MAP_ID, GetCurrentMap() },
                { EVENT_PARAM.WAVE_ID, eventType.wave.ToString() }
            });
        }

        private int GetCurrentHpRate()
        {
            var healthPlane = PlaneController.Instance.GetComponent<HealthManager>();
            var rate = healthPlane.configuration.currentHealth * 1f / healthPlane.configuration.maxHealth;
            if (rate <= 0.1f)
            {
                return 1;
            }
            else if (rate <= 0.3f)
            {
                return 2;
            }
            else if (rate <= 0.5f)
            {
                return 3;
            }
            else if (rate <= 0.8f)
            {
                return 4;
            }
            else if (Math.Abs(rate - 1f) < Mathf.Epsilon)
            {
                return 6;
            }
            else
            {
                return 5;
            }
        }

        private void UpdateCurrentHpRate()
        {
            DataTracking.hpRate = GetCurrentHpRate();
        }

        public void OnMMEvent(PlayerDamagedEvent eventType)
        {
            LogEvent(EVENT_NAME.HP_LOST, new Dictionary<string, string>()
            {
                { EVENT_PARAM.MAP_ID, GetCurrentMap() },
                { EVENT_PARAM.WAVE_ID, GetCurrentWave() },
                { EVENT_PARAM.ENEMY, eventType.enemy },
            });
        }

        private string GetCurrentWave()
        {
            return Manager.Instance?.saveData?.waveId.ToString() ?? "";
        }

        private string GetCurrentMapID()
        {
            return Manager.Instance?.saveData?.mapId.ToString() ?? "";
        }

        private string GetCurrentMap()
        {
            if (DataManager.Instance != null)
            {
                if (DataManager.Instance.map != null)
                {
                    return DataManager.Instance.map.mapCurrent.ToString();
                }

                return "-1";
            }

            return "Dev";
        }


        public void OnMMEvent(ResultWinEvent eventType)
        {
            LogEventMapEnd(1);
            /*LogEvent(EVENT_NAME.GAME_WIN, new Dictionary<string, string>()
            {
                { EVENT_PARAM.MAP, GetCurrentMap() },
                { EVENT_PARAM.SKILL_SET, GetCurrentSkillSet() },
                { EVENT_PARAM.HP_RATE, GetCurrentHpRate().ToString() },
                { EVENT_PARAM.MAP_ID, GetCurrentMapID() },
            });*/
            LogEvent_AF("af_complete_map_" + GetCurrentMap());
        }

        public void OnMMEvent(ResultLoseEvent eventType)
        {
            /*LogEvent(EVENT_NAME.GAME_LOSE, new Dictionary<string, string>()
            {
                { EVENT_PARAM.MAP, GetCurrentMap() },
                { EVENT_PARAM.WAVE, GetCurrentWave() },
                { EVENT_PARAM.SKILL_SET, GetCurrentSkillSet() },
                { EVENT_PARAM.MAP_ID, GetCurrentMapID() },
            });*/
            LogEventWaveEnd((eventType.isGiveUp ? 2 : 0));
            LogEventMapEnd((eventType.isGiveUp ? 2 : 0));
        }

        private void LogEventMapEnd(int winParam)
        {
            var data = new Dictionary<string, string>();
            data.Add(EVENT_PARAM.STAGE_ID, DataTracking.sessionPlayID.ToString());
            CollectDataMap(data);
            AddParamCurrentDurationTimePlay(data);
            data.Add(EVENT_PARAM.WIN, winParam.ToString());
            AddParamAbility(data);
            AddParamEquipment(data);
            AddParamStats(data);
            data.Add(EVENT_PARAM.REROLL, DataTracking.rerollCount.ToString());
            LogEvent(EVENT_NAME.MAP_END, data);
        }

        private string GetCurrentSkillSet()
        {
            var selectedAbilities = Manager.Instance.GetSelectedAbilities();
            StringBuilder stringBuilder = new StringBuilder();
            Dictionary<int, string> abilityCount = new Dictionary<int, string>();
            foreach (var abi in selectedAbilities)
            {
                if (abi.abilityTag == AbilityTags.Shooter)
                {
                    abilityCount.Add(abi.id, abi.upgrade);
                }
                else
                {
                    if (abilityCount.ContainsKey(abi.id))
                    {
                        int curCount = Convert.ToInt32(abilityCount[abi.id]);
                        abilityCount[abi.id] = (++curCount).ToString();
                    }
                    else
                    {
                        abilityCount.Add(abi.id, "0");
                    }
                }
            }

            foreach (var abiId in abilityCount)
            {
                stringBuilder.Append(abiId.Key);
                stringBuilder.Append(":");
                stringBuilder.Append(abiId.Value);
                stringBuilder.Append(";");
            }

            return stringBuilder.ToString();
        }

        public void OnMMEvent(WaveClearEvent eventType)
        {
            if (_trackingPlayTime >= 0f)
            {
                DataTracking.timePlay += Time.time - _trackingPlayTime;
                DataPlayer.SaveData();
            }

            //check clear all stage
            if (UIManager.Instance.PlayPanel.IsWin)
            {
                LogEventWaveEnd(1);
            }
            else
            {
                LogEventWaveEnd(4);
            }

            _trackingPlayTime = -1f;


            LogEvent_AF($"af_complete_wave_{GetCurrentMap()}_{eventType.wave}");
        }

        private void LogEventWaveEnd(int winParam)
        {
            if (winParam != 3)
            {
                UpdateCurrentHpRate();
            }
            var data = new Dictionary<string, string>();
            data.Add(EVENT_PARAM.STAGE_ID, DataTracking.sessionPlayID.ToString());
            CollectDataMap(data);
            AddParamCurrentDurationTimePlay(data);
            data.Add(EVENT_PARAM.WIN, winParam.ToString());
            AddParamAbility(data);
            data.Add(EVENT_PARAM.REROLL, DataTracking.rerollCount.ToString());
            data.Add(EVENT_PARAM.HP_RATE, DataTracking.hpRate.ToString());
            LogEvent(EVENT_NAME.WAVE_END, data);
        }

        private string GetTimeForLog(float time)
        {
            if (time < 0)
            {
                Debug.LogError("Log Time negative");
                return string.Empty;
            }
            else if (time <= 20f)
            {
                return "1";
            }
            else if (time <= 40f)
            {
                return "2";
            }
            else if (time <= 60f)
            {
                return "3";
            }
            else
            {
                return "4";
            }
        }

        public void OnMMEvent(LoadResumeDoneEvent eventType)
        {
            _resumingData = false;
        }

        public void OnMMEvent(FirstWinMapEvent eventType)
        {
            SetPropMaxStage(eventType.map.ToString());
        }

        private void SetPropMaxStage(string data)
        {
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.MAX_STAGE, data);
        }

        private int _totalAdsViewSuccess = -1;

        public int TotalAdsView
        {
            get
            {
                if (_totalAdsViewSuccess == -1)
                {
                    _totalAdsViewSuccess = PlayerPrefs.GetInt(PlayerPrefKey.TOTAL_ADS_VIEW, 0);
                }

                return _totalAdsViewSuccess;
            }
            set { _totalAdsViewSuccess = value; }
        }

        private string _totalAdsRevenue = string.Empty;

        public string TotalAdsRevenue
        {
            get
            {
                if (string.Empty.Equals(_totalAdsRevenue))
                {
                    _totalAdsRevenue = PlayerPrefs.GetString(PlayerPrefKey.TOTAL_ADS_REVENUE, "0");
                }

                return _totalAdsRevenue;
            }
            set { _totalAdsRevenue = value; }
        }

        public void OnMMEvent(AdImpressionEvent eventType)
        {
            var info = eventType.adInfo;
            TotalAdsView++;
            double totalRevenue = info.Revenue + Convert.ToDouble(TotalAdsRevenue);
            TotalAdsRevenue = totalRevenue.ToString(CultureInfo.InvariantCulture);
            PlayerPrefs.SetInt(PlayerPrefKey.TOTAL_ADS_VIEW, TotalAdsView);
            PlayerPrefs.SetString(PlayerPrefKey.TOTAL_ADS_REVENUE, TotalAdsRevenue);
            PlayerPrefs.Save();
            // Debug.Log($"Revenue {TotalAdsRevenue}");
            MyFirebaseManager.SetFirebaseProperty(PlayerPrefKey.TOTAL_ADS_VIEW, TotalAdsView.ToString());
            MyFirebaseManager.SetFirebaseProperty(PlayerPrefKey.TOTAL_ADS_REVENUE, TotalAdsRevenue);

#if HAS_APPSFLYER_SDK
            //send appflyer
            Dictionary<string, string> dictionary = new Dictionary<string, string>() {
                {AppsFlyerParameter.AF_ADPLATFORM, eventType.platform },
                {AppsFlyerParameter.AF_ADSOURCE, info.NetworkName },
                {AppsFlyerParameter.AF_ADUNIT_NAME, info.AdUnitIdentifier },
                {AppsFlyerParameter.AF_ADFORMAT, info.AdFormat },
                {AppsFlyerParameter.AF_VALUE, info.Revenue.ToString(CultureInfo.InvariantCulture) },
                {AppsFlyerParameter.AF_CURRENCY, "USD" },
                { EVENT_PARAM.ADS_LOCATION, GameGlobalManager.RewardAdsPos },
                { EVENT_PARAM.MAP, GetCurrentMap() },
                { EVENT_PARAM.WAVE, GetCurrentWave() },
                
            };
            LogEvent(
                    "af_ad_complete",
                    dictionary,
                    SdkType.AppsFlyer
                );
#endif
        }

        public void OnMMEvent(InfoCharacterChanged eventType)
        {
            bool needSave = false;

            if (DataTracking.highestHp < eventType.currentHp)
            {
                DataTracking.highestHp = eventType.currentHp;
                MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_HP, eventType.currentHp.ToString());
                needSave = true;
            }

            if (DataTracking.highestPower < eventType.currentPower)
            {
                DataTracking.highestPower = eventType.currentPower;
                MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.HIGHEST_POWER, eventType.currentPower.ToString());
                needSave = true;
            }

            if (needSave)
            {
                DataPlayer.SaveData();
            }
        }

        public void OnMMEvent(AccountLevelUpEvent eventType)
        {
            DataTracking.accountLevel = eventType.newLevel;
            MyFirebaseManager.SetFirebaseProperty(FirebasePropKey.ACCOUNT_LEVEL, eventType.newLevel.ToString());
            DataPlayer.SaveData();
        }

        public void OnMMEvent(TrackingCommandSendData eventType)
        {
            LogEvent(eventType.eventName, eventType.dictParam);
        }

        #region read common parameter

        private void AddParamCurrentDurationTimePlay(Dictionary<string, string> dictParam)
        {
            float timePlay = DataTracking.timePlay;
            if (_trackingPlayTime >= 0f)
            {
                timePlay += Time.time - _trackingPlayTime;
            }

            dictParam.Add(EVENT_PARAM.TIME, ((int)timePlay).ToString());
        }

        private void AddParamAbility(Dictionary<string, string> dictParam)
        {
            dictParam.Add(EVENT_PARAM.ABILITY_ACTIVE_ID, DataTracking.abilityActiveId);
            dictParam.Add(EVENT_PARAM.ABILITY_ACTIVE_LEVEL, DataTracking.abilityActiveLevel);
            dictParam.Add(EVENT_PARAM.ABILITY_PASSIVE_ID, DataTracking.abilityPassiveId);
            dictParam.Add(EVENT_PARAM.ABILITY_PASSIVE_LEVEL, DataTracking.abilityPassiveLevel);
        }

        private void UpdateDataAbilitySelected()
        {
            var allSelected = Manager.Instance.GetSelectedAbilities();
            var abiInfos = allSelected
                .Where(x => x.abilityTag == AbilityTags.Shooter || x.abilityTag == AbilityTags.Passive).Select(x =>
                    new AbilitySelectInfo()
                    {
                        id = x.id,
                        level = x.GetUpgradeLevel(),
                        isPassive = x.abilityTag == AbilityTags.Passive
                    }).ToList();
            DataTracking.abilityActiveId = string.Join(",", abiInfos.Where(x => !x.isPassive).Select(x => x.id.ToString()));
            DataTracking.abilityActiveLevel = string.Join(",", abiInfos.Where(x => !x.isPassive).Select(x => x.level.ToString()));
            DataTracking.abilityPassiveId = string.Join(",", abiInfos.Where(x => x.isPassive).Select(x => x.id.ToString()));
            DataTracking.abilityPassiveLevel = string.Join(",", abiInfos.Where(x => x.isPassive).Select(x => x.level.ToString()));
            
            // dictParam.Add(EVENT_PARAM.ABILITY_ACTIVE_ID,
            //     string.Join(",", abiInfos.Where(x => !x.isPassive).Select(x => x.id.ToString())));
            // dictParam.Add(EVENT_PARAM.ABILITY_ACTIVE_LEVEL,
            //     string.Join(",", abiInfos.Where(x => !x.isPassive).Select(x => x.level.ToString())));
            // dictParam.Add(EVENT_PARAM.ABILITY_PASSIVE_ID,
            //     string.Join(",", abiInfos.Where(x => x.isPassive).Select(x => x.id.ToString())));
            // dictParam.Add(EVENT_PARAM.ABILITY_PASSIVE_LEVEL,
            //     string.Join(",", abiInfos.Where(x => x.isPassive).Select(x => x.level.ToString())));
        }

        private void AddParamEquipment(Dictionary<string, string> dictParam)
        {
            dictParam.Add(EVENT_PARAM.EQUIPMENT_ID, DataTracking.equipmentIds);
            dictParam.Add(EVENT_PARAM.EQUIPMENT_LEVEL, DataTracking.equipmentLevels);
        }

        private void AddParamStats(Dictionary<string, string> dictParam)
        {
            dictParam.Add(EVENT_PARAM.POWER, DataTracking.battlePower.ToString(CultureInfo.InvariantCulture));
            dictParam.Add(EVENT_PARAM.HP, DataTracking.battleHp.ToString(CultureInfo.InvariantCulture));
        }

        #endregion

        public void OnMMEvent(PlaneStartFight eventType)
        {
            if (!eventType.isResume)
            {
                DataTracking.battlePower = eventType.planeData.GetFinalValueStat(StatType.damage);
                DataTracking.battleHp = eventType.planeData.GetFinalValueStat(StatType.maxHp);
                DataTracking.equipmentIds =
                    string.Join(",", eventType.planeData.Equipments.Select(x => x.GetItem().ID));
                DataTracking.equipmentLevels =
                    string.Join(",", eventType.planeData.Equipments.Select(x => x.dataExtend.Level));
                DataPlayer.SaveData();
            }
        }

        public void OnMMEvent(ReRollCardEvent eventType)
        {
            DataTracking.rerollCount += 1;
            DataPlayer.SaveData();
        }

        private AbilityItem _selectedAbilityItem;

        public void OnMMEvent(PressSelectCardEventData eventType)
        {
            if (AbilityShow.Count > 0)
            {
                _selectedAbilityItem = null;
                bool isSend = false;
                string upgradeId = string.Empty;
                if (eventType.selectCard is AbilityUpgrade abilityUpgrade) //evo 
                {
                    isSend = true;
                    upgradeId = abilityUpgrade.id;
                }
                else
                {
                    _selectedAbilityItem = (eventType.selectCard as AbilityItem);
                    if (eventType.showEvoOptions)
                    {
                        //skip send later
                    }
                    else
                    {
                        isSend = true;
                    }
                }

                if (isSend)
                {
                    var data = new Dictionary<string, string>();
                    data.Add(EVENT_PARAM.STAGE_ID, DataTracking.sessionPlayID.ToString());
                    CollectDataMap(data);
                    data.Add(EVENT_PARAM.ABILITY_ID_SHOW, string.Join(",", AbilityShow.Select(x => x.id.ToString())));
                    data.Add(EVENT_PARAM.ABILITY_ID_SELECT, (_selectedAbilityItem?.id ?? -1).ToString());
                    data.Add(EVENT_PARAM.ABILITY_LEVEL,
                        _selectedAbilityItem != null ? (_selectedAbilityItem.GetUpgradeLevel() + 1).ToString() : "");
                    //upgrade id
                    data.Add(EVENT_PARAM.UPGRADE_ID, upgradeId);

                    UpdateDataAbilitySelected();
                }

                AbilityShow.Clear();
            }
        }
    }

    [Serializable]
    public struct TrackingCommandSendData
    {
        public string eventName;
        public Dictionary<string, string> dictParam;
    }

    [Serializable]
    public class TutorialSendTracking : BaseTutStep
    {
        public string tutStep;
        public string tutDescription;
        public const string TUT_EVENT_NAME = "tutorial";

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            MMEventManager.TriggerEvent(new TrackingCommandSendData()
            {
                eventName = TUT_EVENT_NAME,
                dictParam = new Dictionary<string, string>()
                {
                    { "tut_step", tutStep },
                    { "tut_description", tutDescription }
                }
            });
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    [Serializable]
    public class AbilitySelectInfo
    {
        public int id;
        public int level;
        public bool isPassive;
    }

    [Serializable]
    public class ItemsAndCategory
    {
        public string category;
        public List<BaseItem> items;
        public HashSet<BaseItem> itemsSet;

        public void BuildItemsSet()
        {
            if (itemsSet == null)
            {
                itemsSet = new HashSet<BaseItem>();
            }

            itemsSet.Clear();
            foreach (var i in items)
            {
                itemsSet.Add(i);
            }
        }

        public bool ContainsItem(BaseItem item)
        {
            return itemsSet.Contains(item);
        }
    }
}