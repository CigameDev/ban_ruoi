using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventMessages
{
    public const string LOAD_PATH_DATA_COMPLETE = "LOAD_PATH_DATA_COMPLETE";
    public const string SET_PATH_FROM_UI = "SET_PATH_FROM_UI";

    public const string POINT_CHANGE_POSITION = "POINT_CHANGE_POSITION";

    public const string ON_DELETE_POINT = "OnDeletePoint";
    public const string ON_POINT_MOVED = "PointMoved";

    public const string ON_GRID_CHANGED = "ON_GRID_CHANGED";

    //formation
    public const string SET_FORMATION_FROM_UI = "SET_FORMATION_FROM_UI";
    public const string LOAD_FORMATION_DATA_COMPLETE = "LOAD_FORMATION_DATA_COMPLETE";

    //Wave.
    public const string ON_LOAD_WAVES_COMPLETE = "ON_LOAD_WAVES_COMPLETE";
    public const string ON_DELETE_PATH_FROM_WAVE = "ON_DELETE_PATH_FROM_WAVE";
    public const string SET_PATH_FROM_UI_TO_WAVE = "SET_PATH_FROM_UI_TO_WAVE";
    public const string UPDATE_PATH_IN_WAVE = "UPDATE_PATH_IN_WAVE";
    public const string UPDATE_FORMATION_IN_WAVE = "UPDATE_FORMATION_IN_WAVE";
    public const string ON_ENEMY_IS_SELECTED = "ON_ENEMY_IS_SELECTED";
    public const string ON_ENEMY_IS_REMOVED = "ON_ENEMY_IS_REMOVED";
    public const string UPDATE_ENEMY_GRID = "UPDATE_ENEMY_GRID";
    public const string UPDATE_ATTACK_PARTERN_IN_WAVE = "UPDATE_ATTACK_PARTERN_IN_WAVE";
    public const string ON_EDIT_WAVE_PATH_MOVED = "ON_EDIT_WAVE_PATH_MOVED";
    public const string ON_DELETE_TRAP_FROM_WAVE = "ON_DELETE_TRAP_FROM_WAVE";
    public const string UPDATE_TRAP_IN_WAVE = "UPDATE_TRAP_IN_WAVE";

    //Map
    public const string ON_LOAD_MAP_COMPLETE = "ON_LOAD_MAP_COMPLETE";
}
