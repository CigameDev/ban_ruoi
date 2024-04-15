using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventsMessages
{
    // Start is called before the first frame update
    public static string PLAY_WAVE_END = "PLAY_WAVE_END";
    public static string PLAY_WAVE_START = "PLAY_WAVE_START";
    public static string WAVE_ENEMY_START = "WAVE_ENEMY_START"; //first enemy line up of wave ready
    public static string PLAY_WAVE_MOTHRERSHIP = "PLAY_WAVE_MOTHERSHIP";
    public static string MOTHERSHIP_MOVEOUT = "MotherShip_MoveOut";
    public static string ACTIVATE_SHIELD = "Activate_Shield";
    public static string UN_ACTIVATE_SHIELD = "UnActivate_Shield";

    public static string CHECK_SELECTED_ITEM_INFO = "CHECK_SELECTED_ITEM_INFO";

    public static string ON_ENEMY_DIE = "ON_ENEMY_DIE";
    public static string ON_CALL_REINFORCEMENT = "ON_CALL_REINFORCEMENT";

    // for tool editor
    public static string ON_EDIT_PATH_CLOSE = "ON_EDIT_PATH_CLOSE";

    // Boss call Minions
    public static string CALL_MINIONS = "CALL_MINIONS";

    public static string CHANGE_NAMEBOSS = "CHANGE_NAMEBOSS";

    public static string CHANGE_PRE_HB_BOSS = "CHANGE_PRE_HB_BOSS";

    public static string CHANGE_CUR_HB_BOSS = "CHANGE_CUR_HB_BOSS";
    public static string ON_BOSS_START_SHOOTING = "ON_BOSS_START_SHOOTING";
    public static string ON_BOSS_PRE_SHOOTING = "ON_BOSS_PRE_SHOOTING";
    public static string ON_BOSS_END_SHOOTING = "ON_BOSS_END_SHOOTING";
    public static string ON_BOSS_TARGET_SHOOTING = "ON_BOSS_TARGET_SHOOTING";
    public static string ON_BOSS_CHANGE_PHASE = "ON_BOSS_CHANGE_PHASE";
    public static string ON_CHANGE_VFXIMPACT_ENEMY = "ON_CHANGE_VFXIMPACT_ENEMY";

    public static string ON_WING_2_START = "ON_WING_2_START";

    public static string WAVE_BOSS_START = "WAVE_BOSS_START";

    public static string ON_OFF_MUSIC = "ON_OFF_MUSIC";

    public static string AIMING_LINE_START_BLINK = "AIMING_LINE_START_BLINK";
    public static string HIDE_CARD_PANEL = "Hide_Card_Panel";
    public static string SHOW_CARD_PANEL = "Show_Card_Panel";

    public static string LUCKY_WHEEL_CLAIM_REWARD = "LUCKY_WHEEL_CLAIM_REWARD";
    public static string SHOW_EXP_SLIDER = "Show_Exp_Slider";
    public static string CHANGE_SPEED_BG = "Change_Speed_BG";
}
