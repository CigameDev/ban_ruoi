using SpaceShip.Core;
using SpaceShip.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrationManager : MonoBehaviour
{
    public static VibrationManager instance;

    private bool isVibration;

    private void Awake()
    {
        if (instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        isVibration = DataManager.Instance.settting.hasVibration;
        Vibration.Init();
    }

    public void VibrationLight()
    {
        if (isVibration ==false) return;

#if UNITY_ANDROID
        Vibration.CancelAndroid();
        Vibration.VibrateAndroid(100);
#elif UNITY_IPHONE
        Vibration.VibrateIOS(ImpactFeedbackStyle.Light);
#endif
    }

    public void VibrationMedium()
    {
        if (isVibration == false) return;


#if UNITY_ANDROID
        Vibration.CancelAndroid();
        Vibration.VibrateAndroid(300);
#elif UNITY_IPHONE
        Vibration.VibrateIOS(ImpactFeedbackStyle.Medium);
#endif
    }
}
