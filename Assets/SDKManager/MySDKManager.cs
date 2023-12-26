using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using ScriptableObjectArchitecture;
using SpaceShip.UI;
using UnityEngine;

#if UNITY_IOS
using UnityEngine.iOS;
#endif


public class MySDKManager : PersistentSingleton<MySDKManager>
{
    public bool isLogged;

    public new static MySDKManager Instance => _instance;

    public GameGlobalConfig gameGlobalConfig;

    protected override void Awake()
    {
        base.Awake();
        if (_instance == this)
        {
            Debug.Log("SDK Manager Awake...");
            StartCoroutine(_Init());
        }
    }


    private void Start()
    {
        //Prevent sleeping form android devices
        //https://docs.unity3d.com/2019.4/Documentation/ScriptReference/Screen-sleepTimeout.html
#if UNITY_ANDROID
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
#else
         Screen.sleepTimeout = SleepTimeout.SystemSetting;
#endif
    }

    public MyFirebaseManager firebaseManager;


    public IntVariable blockLoading;

    IEnumerator _Init()
    {
        Debug.Log("SDK Manager Firebase Init");
        // blockLoading.Value++;
        if (firebaseManager)
            yield return firebaseManager.FirebaseInit();
        yield return new WaitForSeconds(1);
        // blockLoading.Value--;
    }

}