using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataPlayer
{
    public const string ALL_DATA = "all_data";
    public static AllData alldata;
    static DataPlayer()
    {
        alldata = JsonUtility.FromJson<AllData>(PlayerPrefs.GetString(ALL_DATA));
        if (alldata == null)
        {
            alldata = new AllData
            {
                allMap = 19,
                mapUnlocked = 3,
                hasSound = true,
                hasVibration = true,
            };
            SaveData();
        }
    }

    public static void SaveData()
    {
        var json = JsonUtility.ToJson(alldata);
        PlayerPrefs.SetString(ALL_DATA, json);
    }

    public static int GetMapUnlockedValue()
    {
        return alldata.mapUnlocked;
    }
    public static void SetMapUnlockedValue(int level)
    {
        alldata.mapUnlocked = level;
        SaveData();
    }

    public static bool GetHasSound()
    {
        return alldata.hasSound;
    }
    public static void SetHasSound(bool hasSound)
    {
        alldata.hasSound = hasSound;
        SaveData();
    }
    public static bool GetHasVibration()
    {
        return alldata.hasVibration;
    }
    public static void SetHasVibration(bool hasVibration)
    {
        alldata.hasVibration = hasVibration;
        SaveData();
    }
  
}

public class AllData
{
    public int allMap;
    public int mapUnlocked;
    public bool hasSound;
    public bool hasVibration;

}