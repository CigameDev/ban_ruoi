using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrationManager : MonoBehaviour
{
    public static VibrationManager instance;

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
        Vibration.Init();
    }

    public void VibrationLight()
    {
        if (DataPlayer.GetHasVibration() == false) return;

#if UNITY_ANDROID
        Vibration.CancelAndroid();
        Vibration.VibrateAndroid(100);
#elif UNITY_IPHONE
        Vibration.VibrateIOS(ImpactFeedbackStyle.Light);
#endif
    }

    public void VibrationMedium()
    {
        if (DataPlayer.GetHasVibration() == false) return;

#if UNITY_ANDROID
        Vibration.CancelAndroid();
        Vibration.VibrateAndroid(200);
#elif UNITY_IPHONE
        Vibration.VibrateIOS(ImpactFeedbackStyle.Medium);
#endif
    }
}
