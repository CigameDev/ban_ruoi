using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class GameConst
{
    //int
    public const int ALL_LEVEL = 100;
    public const float DELAY_BUTTON_CONTINUE = 1f;
    public const float MAX_SPEED_BG = 35f;

    public const float TIME_SHAKE_ENEMY = 0.05f;
    public const float TIME_SHAKE_ELITE = 0.05f;
    public const float TIME_SHAKE_CHAMPION = 0.05f;

    public const float BACK_DISTANCE_ENEMY = 0.05f;
    public const float BACK_DISTANCE_ELITE = 0.05f;
    public const float BACK_DISTANCE_CHAMPION = 0.05f;

    public const float TIMESCALE_MOTHERSHIP_FAST = 2f;
    public const float Y_MAX_SHOW_WARNINGWAVE = 2f;
    public const float WAIT_TIME_SHOW_CARDPANEL = 0.5f;

    public const float TIME_DELAY_NOTI = 2f;

    //String

    #region ChienHoang

    public const string GAMEPLAY = "GamePlay";
    public const string HOMESCENE = "HomeScene";

    public const string WAVE_PASSED = "WAVE_PASSED";
    public const string NUMBER_WAVE = "NUMBER_WAVE";
    public const string MAP_NAME = "MapName/Map_Name_";
    public const string MAP_DES = "MapDes/Map_Des_";
    public const string HOME_LEVEL = "HomeUI/Home_Level";
    public const string ABILITY_DES = "AbilityDes/";
    public const string ABILITY_NAME = "AbilityName/";

    public const string CHEST_OPEN = "Idle";
    public const string CHEST_UNLOCKED = "Idle_Open";
    public const string CHEST_LOCK = "Idle";
    public const string NOT_ENOUGH_GEM = "UI/NOT_ENOUGH_GEM";
    public const string NOT_ENOUGH_ENERGY = "UI/NOT_ENOUGH_ENERGY";
    public const string PURCHASE_FAIL = "UI/PurchaseFailed";
    public const string LOCK_FEATURE = "UI/LockFeature";
    public const string STAT_KEY = "Inventory/stat_{0}";

    public const string REACHED_LEVEL = "HomeUI/ReachedLevel";
    public const string NOMORE_TODAY = "HomeUI/Quick_Reward_NoMoreToday";
    public const string SHOP = "Shop/";
    public const string TIME_REMAIN = "UI/Remaining";
    public const string STARER_PACK = "STARTER_PACK";
    public const string ID_PACK_GOLD_1 = "GOLD_1";
    public const string ID_PACK_GOLD_2 = "GOLD_2";
    public const string ID_PACK_GOLD_3 = "GOLD_3";
    #endregion


    #region tutorial
    public const string I2_TUTORIAL = "Tutorial/{0}";
    public const string I2_TUTORIAL_GIRL_NAME= "Tutorial/girl_name";
    #endregion

    public struct RESOURCE_LOCATION
    {
        public const string FIRST_TIME = "first_time_open";
        public const string CHEAT = "cheat";
        public const string COMBINE = "combine";
        public const string EQUIPMENT_UPGRADE = "equip_upgrade";
        public const string EQUIPMENT_QUICK_UPGRADE = "quick_upgrade";
        public const string TUTORIAL_UPGRADE = "tut_upgrade";
        public const string TUTORIAL_BIG_CHEST = "tut_big_chest";
        public const string TUTORIAL_ADD_ITEM = "tut_add_action_";
        public const string BUY_ENERGY_ADS = "buy_energy_ads";
        public const string BUY_ENERGY_GEM = "buy_energy_gem";
        public const string ENERGY_RECOVER = "energy_recover";
    }
}