using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using ScriptableObjectArchitecture;
using SpaceShip.Core;

public class MissionManager:MonoBehaviour
{
    public static MissionManager Instance;
    public MissionDataSO listMission;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        listMission.OnInit(this);
        foreach (MissionData mission in listMission.missions)
        {
            mission.OnInit(this);
            mission.RegisterEvent();
        }
    }

    private void OnEnable()
    {
        foreach (MissionData mission in listMission.missions)
        {
            mission.RegisterEvent();
        }
    }

    private void OnDisable()
    {
        foreach (MissionData mission in listMission.missions)
        {
            mission.UnregisterEvent();
        }
    }

    public void SetNotification() { }
}

[Serializable]

public class MissionDataList
{
    public List<MissionData> missionDatas;
}