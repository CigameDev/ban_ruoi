using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using SpaceShip.Core;
using UnityEngine;

public static class DataPlayer
{
    public const string ALL_DATA = "all_data";
    public static AllData alldata;
    public const string KEY_RESOURCE_TRACKING = "resoure_tracking";
    public static ResourceTracking resourceTracking;

    static DataPlayer()
    {
        alldata = JsonUtility.FromJson<AllData>(PlayerPrefs.GetString(ALL_DATA));
        bool isSave = false;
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
            isSave = true;
        }

        resourceTracking = JsonUtility.FromJson<ResourceTracking>(PlayerPrefs.GetString(KEY_RESOURCE_TRACKING));
        if (resourceTracking == null)
        {
            resourceTracking = new ResourceTracking();
            isSave = true;
        }

        if (isSave)
        {
            SaveData();
        }
    }

    public static void SaveData()
    {
        var json = JsonUtility.ToJson(alldata);
        PlayerPrefs.SetString(ALL_DATA, json);
    }

    public static void SaveResourceTracking()
    {
        var json = JsonUtility.ToJson(resourceTracking);
        PlayerPrefs.SetString(KEY_RESOURCE_TRACKING, json);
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
    public float timePlay;
    public double battlePower;
    public double battleHp;
    public string equipmentIds;
    public string equipmentLevels;
    public int rerollCount;
    public string abilityActiveId;
    public string abilityActiveLevel;
    public string abilityPassiveId;
    public string abilityPassiveLevel;
    public int hpRate;
}


[System.Serializable]
public class ResourceTracking
{
    public List<ResourceTrackingInfo> data;

    public List<ResourceTrackingInfo> Data
    {
        get
        {
            if (data == null)
            {
                data = new List<ResourceTrackingInfo>();
            }

            return data;
        }
    }

    private Dictionary<string, ResourceTrackingInfo> dictTracking;

    public Dictionary<string, ResourceTrackingInfo> DictTracking
    {
        get
        {
            if (dictTracking == null)
            {
                dictTracking = new Dictionary<string, ResourceTrackingInfo>();
                if (data != null)
                {
                    foreach (var d in data)
                    {
                        Debug.Log($"Data {d.itemId}");
                    }
                    foreach (var item in data)
                    {
                        dictTracking.Add(item.itemId, item);
                    }
                }
            }

            return dictTracking;
        }
    }

    private void CheckAddItem(BaseItem getItem)
    {
        if (!DictTracking.ContainsKey(getItem.ID))
        {
            DictTracking.Add(getItem.ID, new ResourceTrackingInfo()
            {
                itemId = getItem.ID
            });
            Data.Add(DictTracking[getItem.ID]);
        }
    }

    public void AddTotalBought(BaseItem getItem, int dif)
    {
        CheckAddItem(getItem);
        DictTracking[getItem.ID].totalBought += dif;
    }


    public string GetTotalBought(BaseItem getItem)
    {
        CheckAddItem(getItem);
        return DictTracking[getItem.ID].totalBought.ToString();
    }

    public void AddTotalEarn(BaseItem getItem, int dif)
    {
        CheckAddItem(getItem);
        DictTracking[getItem.ID].totalEarn += dif;
    }

    public string GetTotalEarn(BaseItem getItem)
    {
        CheckAddItem(getItem);
        return DictTracking[getItem.ID].totalEarn.ToString();
    }

    public void AddTotalSpent(BaseItem getItem, int dif)
    {
        CheckAddItem(getItem);
        DictTracking[getItem.ID].totalSpent += (-1 * dif);
    }

    public string GetTotalSpent(BaseItem getItem)
    {
        CheckAddItem(getItem);
        return DictTracking[getItem.ID].totalSpent.ToString();
    }
}

[Serializable]
public class ResourceTrackingInfo
{
    public string itemId;
    public BigInteger totalEarn;
    public BigInteger totalBought;
    public BigInteger totalSpent;
}