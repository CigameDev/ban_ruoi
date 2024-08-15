using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SpaceShip.Core;

#if HAS_FIREBASE_SDK
using Firebase.Crashlytics;
using Firebase.Extensions;
using Firebase.RemoteConfig;
#endif

public class RemoteConfigManager : MonoBehaviour { 

    public static string REMOTE_CONFIG_VARIABLE = "enable_map_test";
    public static string REMOTE_CONFIG_HP_MULTIPLE = "hp_multiple";
#if HAS_FIREBASE_SDK
    public Firebase.FirebaseApp app = null;

    void Start()
    {
        InitializeFirebaseAndStartGame();
    }

    private void InitializeFirebaseAndStartGame()
    {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(
      previousTask =>
      {
          var dependencyStatus = previousTask.Result;
          if (dependencyStatus == Firebase.DependencyStatus.Available)
          {
              // Create and hold a reference to your FirebaseApp,
              app = Firebase.FirebaseApp.DefaultInstance;
              // Set the recommended Crashlytics uncaught exception behavior.
              Crashlytics.ReportUncaughtExceptionsAsFatal = true;
              SetRemoteConfigDefaults();
          }
          else
          {
              UnityEngine.Debug.LogError(
                 $"Could not resolve all Firebase dependencies: {dependencyStatus}\n" +
                 "Firebase Unity SDK is not safe to use here");
          }
      });
    }

    private void SetRemoteConfigDefaults()
    {
        var defaults = new System.Collections.Generic.Dictionary<string, object>();
        defaults.Add(REMOTE_CONFIG_VARIABLE, false);
        defaults.Add(REMOTE_CONFIG_HP_MULTIPLE, 1);
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        remoteConfig.SetDefaultsAsync(defaults).ContinueWithOnMainThread(
           previousTask =>
           {
               FetchRemoteConfig(InitializeCommonDataAndStartGame);
           }
        );
    }

    private void InitializeCommonDataAndStartGame()
    {
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var enable = remoteConfig.GetValue(REMOTE_CONFIG_VARIABLE).StringValue;
        var hpMultiple = remoteConfig.GetValue(REMOTE_CONFIG_HP_MULTIPLE).StringValue;
        GameDatabase.Instance.ABTestEnabled = enable == "true";
        GameDatabase.Instance.ABTestHpMul = float.Parse(hpMultiple);
    }

    public void FetchRemoteConfig(System.Action onFetchAndActivateSuccessful)
    {
        if (app == null)
        {
            Debug.LogError($"Do not use Firebase until it is properly initialized by calling {nameof(InitializeFirebaseAndStartGame)}.");
            return;
        }

        Debug.Log("Fetching data...");
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        remoteConfig.FetchAsync(System.TimeSpan.Zero).ContinueWithOnMainThread(
           previousTask =>
           {
               if (!previousTask.IsCompleted)
               {
                   Debug.LogError($"{nameof(remoteConfig.FetchAsync)} incomplete: Status '{previousTask.Status}'");
                   return;
               }
               ActivateRetrievedRemoteConfigValues(onFetchAndActivateSuccessful);
           });
    }

    private void ActivateRetrievedRemoteConfigValues(System.Action onFetchAndActivateSuccessful)
    {
        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var info = remoteConfig.Info;
        if (info.LastFetchStatus == LastFetchStatus.Success)
        {
            remoteConfig.ActivateAsync().ContinueWithOnMainThread(
               previousTask =>
               {
                   Debug.Log($"Remote data loaded and ready (last fetch time {info.FetchTime}).");
                   onFetchAndActivateSuccessful();
               });
        }
    }

#endif
}
