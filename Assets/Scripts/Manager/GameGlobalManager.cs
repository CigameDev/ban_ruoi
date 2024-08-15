using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using LoogLib.Utils;
using MEC;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SdkService.Components.Ads;
using SdkService.Components.Tracking;
using Sirenix.OdinInspector;
using UnityEngine;

    public class GameGlobalManager : MonoBehaviour
        // , GameInfoSupply
    {
        public static bool isNoAds = false;
        private static GameGlobalManager _instance;
        public static GameGlobalManager Instance => _instance;
        private static string _actionLocation;
        public static string ActionLocation
        {
            get
            {
                return _actionLocation;
            }
            set
            {
                _actionLocation = value;
            }
        }

        private static bool _iapAction;
        
        public static bool IapAction
        {
            get
            {
                return _iapAction;
            }
            set
            {
                _iapAction = value;
            }
        }

        public static bool IsRewardAdsReady =>
            AdsService.Instance == null || AdsService.Instance.IsRewardedAvailable;

        public bool enableDebugLog = true;

        public GameStateVariable gameStateVariable;
        public PlayerDataVariable playerDataVariable;

        public GameEvent eventCommandCheckInternet;
        public GameEvent eventPlayerDataLoaded;
        public GameEvent eventWatchAdsMission;

        private void Awake()
        {
            _instance = this;
            Debug.unityLogger.logEnabled = enableDebugLog;

            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            Application.targetFrameRate = 60;
            // MonitorNewDay();
        }

        // private void MonitorNewDay()
        // {
        //     var timeNextDay = UIConstants.GetRemainSecondsNextDay();
        //     Timing.CallDelayed((float)timeNextDay, Segment.RealtimeUpdate,
        //         () => { MMEventManager.TriggerEvent(new NewDayEvent()); });
        // }


        private void Update()
        {
            // foreach (var action in ActionAppStarts)
            // {
            //     action.OnUpdate();
            // }

            if (!isPress)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    isPress = true;
                }
            }
        }

        /*public void RegisterActionAppStart(IActionAppStart actionAppStart)
        {
            if (ActionAppStarts.Contains(actionAppStart)) return;
            ActionAppStarts.Add(actionAppStart);
            actionAppStart.OnStartApp(this);
        }

        public void UnRegisterActionAppStart(IActionAppStart actionAppStart)
        {
            ActionAppStarts.Remove(actionAppStart);
        }
        private void OnDataLoaded()
        {
            foreach (var action in ActionAppStarts)
            {
                action.DeActive();
            }

            ActionAppStarts.Clear();
            ActionAppStarts.AddRange(playerDataVariable.Value.AppStartActionsList);

            foreach (var action in ActionAppStarts.ToList()) //clone list to avoid some action remove when start
            {
                action.OnStartApp(this);
            }
        }
        */

        void OnEnable()
        {
            gameStateVariable.AddListener(OnGameStateChanged);
            OnGameStateChanged();
            // eventPlayerDataLoaded.AddListener(OnDataLoaded);
            // OnDataLoaded();
        }

        

        void OnDisable()
        {
            gameStateVariable.RemoveListener(OnGameStateChanged);
            // eventPlayerDataLoaded.RemoveListener(OnDataLoaded);
        }

        private void OnGameStateChanged()
        {
        }

        public void CheckingInternet()
        {
            // if (TSTFirebaseManager.required_internet)
            // {
            //     eventCommandCheckInternet?.Raise();
            // }
        }

        #region ads

        Coroutine _preventBlock;
        public PopupInfoGameEvent eventOpenPopup;
        public GameEvent eventCommandShowLoading;
        public GameEvent eventCommandHideLoading;

        public GameEvent eventCommandShowInterstitial;
        private static float _lastTimeInterstitialAds = -1f;
        private static float _lastTimeRewardAds = -1f;

        [SerializeField] private static float timeBetweenInterAds = 60f;

        // [FoldoutGroup("InterstitialAds")][SerializeField] private bool testAdsSuccess = true;
        private static bool isGetRemoteTimeInterAds = false;
        private Action ActionOnRewardNoReady;
        private Action ActionViewSuccess;
        private Action ActionViewFailed;

        public float timePreventBlock = 10f;

        private static void ShowInterstitialProxy(bool check = true)
        {
            if (AdsService.Instance == null) return;
            ShowIntertital();
            // if (check)
            // {
            //     CheckShowInterstitial();
            // }
            // else
            // {
            //     if (!CheckShowInterstitialCommon()) return;
            //     ShowIntertital();
            // }
        }

        private static void ShowIntertital()
        {
            AdsService.Instance.ShowInterstitial("test", () => { });
        }

        public static void ShowInterstitialProxy(string location, bool check = true)
        {
            levelInterPlay = levelPlay;
            GameGlobalManager.InterAdsPos = location;
            ShowInterstitialProxy(check);
        }

        public static void ShowRewardAdsProxy(string location, Action OnViewSuccess, Action OnRewardNoReady,
            Action OnViewFailed)
        {
#if UNITY_EDITOR || DEV
        OnViewSuccess?.Invoke();
        return;
#endif
        if (_instance == null || AdsService.Instance == null || !AdsService.Instance.IsAvailable || isNoAds) OnViewSuccess?.Invoke();
            else
            {
                Instance.ShowRewardAds(location, OnViewSuccess, OnRewardNoReady, OnViewFailed);
            }
        }

        private void ShowRewardAds(string location, Action OnViewSuccess, Action OnRewardNoReady, Action OnViewFailed)
        {
            ActionOnRewardNoReady = OnRewardNoReady;
            ActionViewSuccess = OnViewSuccess;
            ActionViewFailed = OnViewFailed;
            if (!IsRewardAdsReady)
            {
                ShowPopupNoAds();
            }
            else
            {
                StartPreventBlock();
                GameGlobalManager.RewardAdsPos = location;
                GameGlobalManager.SetFirebaseProperty(GameGlobalManager.FB_PROPERTY_LAST_ACTION,
                    "rewardShow" + GameGlobalManager.Instance.GetRewardAdsRequestPos());

                Action<bool> callbackResult = (result) =>
                {
                    _lastTimeRewardAds = Time.realtimeSinceStartup;
                    StopPreventBlock(result);
                    eventCommandShowLoading.Raise();

                    if (result)
                    {
                        // Show Ads

                        eventCommandHideLoading.Raise();
                        eventWatchAdsMission?.Raise();
                        OnViewSuccess?.Invoke();
                    }
                    else
                    {
                        // Show Ads FAiled
                        ShowPopupAdsFailed();

                        // OnViewAdsFailed();
                    }
                };

                AdsService.Instance.ShowRewardVideo(location,location, callbackResult);
            }
        }

        [Button]
        private void ShowPopupNoAds()
        {
            eventOpenPopup.Raise(new PopupInfo()
            {
                title = "No Video Available",
                // message = "There are currently no Ads.\r\nYou can claim coins without bonus or waiting for ads?",
                message = "There are currently no videos.",
                okText = "OK",
                onOk = () => { ActionOnRewardNoReady?.Invoke(); },
                // onCancel = () =>
                // {
                //     OnViewAdsFailed();
                // }
            });
        }

        [Button]
        private void ShowPopupAdsFailed()
        {
            eventCommandHideLoading.Raise();
            eventOpenPopup.Raise(new PopupInfo()
            {
                title = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Home_NoAds_Title"),
                // message = "There are currently no Ads.\r\nYou can claim coins without bonus or waiting for ads?",
                message = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Home_NoAds_Mes"),
                okText = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Home_NoAds_btn"),
                onOk = () => { ActionViewFailed?.Invoke(); },
                // onCancel = () =>
                // {
                //     OnViewAdsFailed();
                // }
            });
        }

        private void StartPreventBlock()
        {
            eventCommandShowLoading.Raise();
            // TSTAdsManager.Instance.onRewardedFinished += StopPreventBlock;
            if (_preventBlock != null) StopCoroutine(_preventBlock);
            _preventBlock = StartCoroutine(PreventBlock());
        }

        private void StopPreventBlock(bool success)
        {
            // TSTAdsManager.Instance.onRewardedFinished = null;
            eventCommandHideLoading.Raise();
            if (_preventBlock != null) StopCoroutine(_preventBlock);
            _preventBlock = null;
        }

        private bool isPress = false;

        private IEnumerator PreventBlock()
        {
            var delay = new WaitForEndOfFrame();

            yield return new WaitForSecondsRealtime(timePreventBlock);
            isPress = false;
            while (true)
            {
                yield return delay;
                Debug.Log("Ads PreventBlock Wait");
                if (isPress)
                {
                    Debug.Log("Ads PreventBlock Press");
                    eventCommandHideLoading.Raise();
                    ActionViewFailed?.Invoke();
                    _preventBlock = null;
                    // TSTAdsManager.Instance.onRewardedFinished = null;
                    yield break;
                }
            }

        }
        /*private IEnumerator PreventBlock()
        {
            yield return new WaitForSecondsRealtime(timePreventBlock);
            // Debug.Log("ThangTT View Ads Failed because failed view ads");
            eventCommandHideLoading.Raise();
            ActionViewFailed?.Invoke();
            _preventBlock = null;
            TQCAdsManager.Instance.onRewardedFinished = null;
        }*/

        #endregion

        #region firebase supply info

        public static int levelPlay;
        public static int levelInterPlay;
        public static string InterAdsPos;
        public static string RewardAdsPos;

        public string GetInterAdsRequestPos()
        {
            return InterAdsPos;
        }

        public string GetRewardAdsRequestPos()
        {
            return RewardAdsPos;
        }

        public string GetLevel()
        {
            return GameGlobalManager.levelPlay.ToString();
            // return playerDataVariable.Value.ModePlay + "_" + playerDataVariable.Value.LevelPlay.ToString();
        }

        #endregion

        #region firebase

        public static string FB_PROPERTY_LAST_ACTION = "latestAction";
        public static string LAST_ACTION;

        public static void SetFirebaseProperty(string name, string value)
        {
            if (MyFirebaseManager.Instance != null)
            {
                if (FB_PROPERTY_LAST_ACTION.Equals(name))
                {
                    LAST_ACTION = value;
                }

                MyFirebaseManager.SetFirebaseProperty(name, value);
            }
        }


        #endregion


        #region internet checking

        public static bool CheckInternetAvaiable()
        {
            return NetworkInterface.GetIsNetworkAvailable();
        }

        #endregion

        private static List<string> noAdsLocks;

        public static void MakeNoAds(string lockId)
        {
            //todo: make no ads
            Debug.Log("make No ads");
            if (noAdsLocks == null)
            {
                noAdsLocks = new List<string>();
            }

            noAdsLocks.Add(lockId);
            if (noAdsLocks.Count > 0)
            {
                //make no ads
                isNoAds = true;
            }

            DelayUpdateStatusNoAds();
        }


        public static void StopNoAds(string lockId)
        {
            //todo: make stop no ads
            Debug.Log("make stop No ads");
            noAdsLocks?.RemoveAll(x => x == lockId);
            if (noAdsLocks == null || noAdsLocks.Count == 0)
            {
                //make stop no ads
                isNoAds = false;
            }

            DelayUpdateStatusNoAds();
        }

        private static void DelayUpdateStatusNoAds()
        {
            //delay to avoid some case change for refresh
            // Timing.CallDelayed(0.1f, Segment.RealtimeUpdate,
            //     () => { GlobalVariables.Instance.boughtNoAds.Value = isNoAds; });
        }

        public static string currentChapterShowAds;
        public static string GetCurrentChapter()
        {
            var overrideChapterLog = currentChapterShowAds;
            if (!string.IsNullOrWhiteSpace(overrideChapterLog))
            {
                currentChapterShowAds = string.Empty; //prevent override too much
            }

            return string.Empty;
                // string.IsNullOrWhiteSpace(overrideChapterLog) ? 
                // ((HomePopupManager.isHome
                //     ? "0"
                //     : (GlobalUIConfig.Instance.IsPlayOtherMode()
                //         ? "-"+GlobalUIConfig.Instance.otherModeVariable.Value
                //         : GlobalUIConfig.Instance.chapterVariable.Value.ToString())
                // )) : overrideChapterLog;
        }
    }

    [System.Serializable]
    public class NewDayEvent
    {
    }

    //dummy class
    // public class TSTFirebaseManager
    // {
    //     public static TSTFirebaseManager Instance;
    //     public static GameGlobalManager GameInfoSupply;
    //     public static bool required_internet;
    //
    //     public static void LogEventProxy(SendEventOptions sendEventOptions, string key, object[] parameter)
    //     {
    //     }
    //
    //     public static void SetFirebaseProperty(string name, string value)
    //     {
    //     }
    // }

    [System.Serializable]
    public class SendEventOptions
    {
        public bool firebase = true;
        public bool appFlyer = false;
        public bool numberFormat = false;
    }