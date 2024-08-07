using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "ListMissions", menuName = "Mission/ListMissionSO")]

public class MissionDataSO : SerializedScriptableObject
{
    public List<MissionData> missions;

    public List<MissionData> missionRewards;

    public Dictionary<string, GameEvent> dictMissionEvents;

    public Dictionary<string, BaseItem> baseItemConfig;

    private bool isReset;
    [SerializeField]
    private long dateTimeTicks;
    public System.DateTime lastResetDate
    {
        get => new System.DateTime(dateTimeTicks);
        set => dateTimeTicks = value.Ticks;
    }
    private MissionManager missionManager;

    [Button]
    public void LoadDataFromDB()
    {
        var entities = Bgdb_Missions.FindEntities(e => !string.IsNullOrEmpty(e.Bgdb_name));
        for (var i = 0; i < entities.Count; i++)
        {
            var entity = entities[i];
            var missionData = missions[i];
            string rewardDataString = entity.Bgdb_Rewards;
            if (!string.IsNullOrEmpty(rewardDataString))
            {
                missionData.rewards = PareReward(rewardDataString);
            }
            missionData.missionRequirement = int.Parse(entity.Bgdb_Requirements);
            //missionData.name = entity.Bgdb_mission_name;
            missionData.i2CodeName = entity.Bgdb_i2_key;
            missionData.mission_descripion = entity.Bgdb_mission_description;
            if (dictMissionEvents.ContainsKey(entity.Bgdb_i2_key))
            {
                missionData.gameEvent = dictMissionEvents[entity.Bgdb_i2_key];
            }
        }
        LoadMissionRewards();
    }

    private void LoadMissionRewards()
    {
        var entities = Bgdb_MissionRewards.FindEntities(e => !string.IsNullOrEmpty(e.Bgdb_name));
        for (var i = 0; i < entities.Count; i++)
        {
            var entity = entities[i];
            var missionData = missionRewards[i];
            string rewardDataString = entity.Bgdb_Rewards;
            if (!string.IsNullOrEmpty(rewardDataString))
            {
                missionData.rewards = PareReward(rewardDataString);
            }
            missionData.missionRequirement = int.Parse(entity.Bgdb_Requirements);
        }
    }

    private IReward PareReward(string rewardDataString)
    {
        string[] rewardPairs = rewardDataString.Split('|');
        if (rewardPairs.Length == 1)
        {
            return CreateReward(rewardPairs[0]);
        }
        else if (rewardPairs.Length > 0)
        {
            ListReward listReward = new ListReward();
            listReward.rewards = rewardPairs.Select(rp => CreateReward(rp)).Where(reward => reward != null).ToList();
            return listReward;
        }
        return null;
    }

    private IReward CreateReward(string rewardPair)
    {
        string[] rewardData = rewardPair.Split(';');
        string name = rewardData[0];
        BaseItem baseItem = baseItemConfig.FirstOrDefault(x => x.Key == name).Value;
        if (baseItem != null)
        {
            if (baseItem is ItemPackage itemPackage)
            {
                return new PackageReward { item = itemPackage, amount = int.Parse(rewardData[1]) };
            }
            else
            {
                return new ItemInventoryReward { item = baseItem, amount = int.Parse(rewardData[1]) };
            }
        }
        return null;
    }

    public void OnInit(MissionManager manager)
    {
        missionManager = manager;
        LoadState();
        CheckAndReset();
    }

    private void CheckAndReset()
    {
        System.DateTime today = System.DateTime.UtcNow.Date;
        ResetData();
        if (lastResetDate != today)
        {
            ResetVariable();
            lastResetDate = today;
            isReset = true;
            ResetData();
        }
    }

    private void ResetVariable()
    {
        isReset = false;
        Debug.Log("Variable has been reset.");
    }

    private void LoadState()
    {
        if(dateTimeTicks <= 0)
        {
            lastResetDate = System.DateTime.UtcNow.Date;
        }
    }

    private void ResetData()
    {
        var points = GameDatabase.Instance.playerDataVariable.missionPointVariable.Value;
        GameDatabase.Instance.dataPlayer.Value.inventory.RemoveItem(GameDatabase.Instance.missionPoint, points);
        foreach (MissionData mission in missions)
        {
            mission.Reset();
        }
        foreach(MissionData missionReward in missionRewards)
        {
            missionReward.isClaimed = false;
        }
    }
}
