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
                totalGold = 2000,
                skillPoint = 20,
                evolutionPoint = 20,
                idTalentUnlocked = 0,
                lastIDLearnedNormal = -1,
                listIDTalentLearned = new(),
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

    public static void SetMapCurrent(int value)
    {
        alldata.mapCurrent = value;
        SaveData();
    }
    public static bool GetHasMusic()
    {
        return alldata.hasMusic;
    }
    public static void SetHasMusic(bool hasSound)
    {
        alldata.hasMusic = hasSound;
        SaveData();
    }

    public static bool GetHasSoundEffect()
    {
        return alldata.hasSoundEffect;
    }
    public static void SetHasSoundEffect(bool hasSoundEffect)
    {
        alldata.hasSoundEffect = hasSoundEffect;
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

    public static void SetHasDmgOnOff(bool hasDmgOnOff)
    {
        alldata.hasDmgOnOff = hasDmgOnOff;
        SaveData();
    }

    public static void SetHasAnimSpeedOnOff(bool hasAnimSpeedOnOff)
    {
        alldata.hasAnimSpeedOnOff = hasAnimSpeedOnOff;
        SaveData();
    }

    public static void SetMoveMode(int moveMode)
    {
        alldata.moveMode = moveMode;
        SaveData();
    }
    public static void SetWinAll()
    {
        alldata.winAll = true;
        SaveData();
    }

    public static void SetValueWavePassed(int value)
    {
        alldata.wavePassed = value;
        SaveData();
    }

    public static void SetIdTalentUnlocked(int value)
    {
        alldata.idTalentUnlocked = value;
        SaveData();
    }
    public static void AddIdTalentLearned(int value)
    {
        if (alldata.listIDTalentLearned.Contains(value))
        {
            return;
        }
        alldata.listIDTalentLearned.Add(value);
        SaveData();
    }
    public static void SetIDMaxLearnedNormal(int value)
    {
        if (value < alldata.lastIDLearnedNormal) return;
        alldata.lastIDLearnedNormal = value;
        SaveData();
    }
}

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
    public float totalGold;
    public int skillPoint;
    public int evolutionPoint;
    public int idTalentUnlocked;
    public int lastIDLearnedNormal;
    public List<int> listIDTalentLearned;

}