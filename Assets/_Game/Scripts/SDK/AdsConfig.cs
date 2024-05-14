using System.Collections;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.SDK
{
	public class AdsConfig : ScriptableObject
    {
        public static readonly string SDK_CONFIGURATION_ASSET_PATH = Path.Combine(SDKConstants.SDK_RESOURCES_PATH, SDKConstants.SDK_ADS_CONFIG_NAME + ".asset");

        [BoxGroup("Admob")] public string AndroidAdmobAppOpenId;
        [BoxGroup("Admob")] public string[] AndroidAdmobAppOpenWaterFall;
        [BoxGroup("Admob")] public string AndroidAdmobBannerId;
        [BoxGroup("Admob")] public string AndroidAdmobInterstitialId;
        [BoxGroup("Admob")] public string AndroidAdmobRewardedId;
        [BoxGroup("Admob")] public string AndroidAdmobRewardedInterstitialId;
        [BoxGroup("Admob")] public string IOSAdmobAppOpenId;
        [BoxGroup("Admob")] public string[] IOSAdmobAppOpenWaterFall;
        [BoxGroup("Admob")] public string IOSAdmobBannerId;
        [BoxGroup("Admob")] public string IOSAdmobInterstitialId;
        [BoxGroup("Admob")] public string IOSAdmobRewardedId;
        [BoxGroup("Admob")] public string IOSAdmobRewardedInterstitialId;

        [BoxGroup("Max Mediation")] public string MaxSdkKey;
        [BoxGroup("Max Mediation")] public string AndroidMaxBannerAdUnit;
        [BoxGroup("Max Mediation")] public string AndroidMaxInterstitialAdUnit;
        [BoxGroup("Max Mediation")] public string AndroidMaxRewardedAdUnit;
        [BoxGroup("Max Mediation")] public string IOSMaxBannerAdUnit;
        [BoxGroup("Max Mediation")] public string IOSMaxInterstitialAdUnit;
        [BoxGroup("Max Mediation")] public string IOSMaxRewardedAdUnit;

        [BoxGroup("IronSource Mediation")] public bool IsTestMode;
        [BoxGroup("IronSource Mediation")] public string AndroidIronSourceAppKey;
        [BoxGroup("IronSource Mediation")] public string IOSIronSourceAppKey;
        [BoxGroup("IronSource Mediation")] public string AndroidIronSourceTestKey;
        [BoxGroup("IronSource Mediation")] public string IOSIronSourceTestKey;

        [BoxGroup("Huawei Ads")] public string AndroidHuaweiBannerAdUnit;
        [BoxGroup("Huawei Ads")] public string AndroidHuaweiInterstitialAdUnit;
        [BoxGroup("Huawei Ads")] public string AndroidHuaweiRewardedAdUnit;
        [BoxGroup("Huawei Ads")] public string AndroidHuaweiRewardedInterstitialAdUnit;
    }
	
}