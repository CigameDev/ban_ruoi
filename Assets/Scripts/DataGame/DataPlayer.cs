using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
                mapUnlocked = 1,
                mapCurrent = 1,
                hasMusic = true,
                hasSoundEffect = true,
                hasVibration = true,
                hasDmgOnOff = true,
                hasAnimSpeedOnOff = true,
                moveMode = 0,//cham vao may bay ,=0 khong can cham vao may bay
                winAll = false,
                wavePassed = 0,
        };
            SaveData();
        }
    }

    public static void SaveData()
    {
        var json = JsonUtility.ToJson(alldata);
        PlayerPrefs.SetString(ALL_DATA, json);
    }

   
   
}
[System.Serializable]
public class AllData
{
    public int mapUnlocked;
    public int mapCurrent;
    public bool hasMusic;
    public bool hasSoundEffect;
    public bool hasVibration;
    public bool hasDmgOnOff;
    public bool hasAnimSpeedOnOff;
    public int moveMode;
    public bool winAll;
    public int wavePassed;
}