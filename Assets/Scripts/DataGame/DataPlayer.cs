using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
                usedAbilityIDs = new(),
                firstTimeEnterGame = true,
                hasMusic = true,
                hasSoundEffect = true,
                hasVibration = true,
                moveMode = 1,
                firstWin = false,
                hasRequestedRate = false,
        };
            SaveData();
        }

       
    }

    public static void SaveData()
    {
        var json = JsonUtility.ToJson(alldata);
        PlayerPrefs.SetString(ALL_DATA, json);
    }

    public static void AddIDAbility(int id)
    {
        if (alldata.usedAbilityIDs.Contains(id)) return;

        alldata.usedAbilityIDs.Add(id);
        SaveData();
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
    public bool firstTimeEnterGame;
    public List<int> usedAbilityIDs;

    public bool hasMusic;
    public bool hasSoundEffect;
    public bool hasVibration;
    public int moveMode;
    public bool firstWin;
    public bool hasRequestedRate;
    public int lastBattleResult = 0;

    public DataTracking dataTracking;

    public DataTracking DataTracking
    {
        get
        {
            if (dataTracking == null)
            {
                dataTracking = new DataTracking();
            }
            return dataTracking;
        }
    }
    public bool IsLastResultWin => lastBattleResult == 1;
    public bool IsLastResultLose => lastBattleResult == -1;
}

[System.Serializable]
public class DataTracking
{
    public int iapCount;
    public int iaaCount;
    public float iapRevenue;
    public float iaaRevenue;
    public int remainingGold;
    public BigInteger totalGoldEarn;
    public int remainingGem;
    public BigInteger totalGemEarn;
    public int accountLevel;
    public int highestPower;
    public int highestHp;
    public DateTime createDate = DateTime.MinValue;
    public int sessionPlayID;
}