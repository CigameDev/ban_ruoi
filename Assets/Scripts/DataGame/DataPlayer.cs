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
                hasDmgOnOff = true,
                wavePassed = 0,
                firstTimeMotherShip = true,
                canRevive = true,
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
    public bool hasDmgOnOff;
    public int wavePassed;
    public bool firstTimeMotherShip;
    public bool canRevive;
}