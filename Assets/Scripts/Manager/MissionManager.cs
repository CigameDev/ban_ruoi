using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System.Linq;
using MoreMountains.Tools;

public class MissionManager:MonoBehaviour, MMEventListener<EnemyDieEvent>
{
    public static MissionManager Instance;
    public MissionDataSO listMission;
    public GameEvent eventEnemyDie;
    public GameEvent eventBossDie;
    public GameEvent eventClaimEnergy;
    public GameEvent eventShowAds;
    public GameEvent eventShowNotification;
    public GameEvent eventHideNotification;
    public BoolVariable hasReward;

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
        SetCurrentPoints();
        CountRewards();
    }

    private void OnEnable()
    {
        foreach (MissionData mission in listMission.missions)
        {
            mission.RegisterEvent();
        }
        SetCurrentPoints();
        MMEventManager.AddListener(this);
        Inventory.onInventoryChangeEvent -= OnInventoryChanged;
        Inventory.onInventoryChangeEvent += OnInventoryChanged;
        //StartCoroutine(LazyAddListener());
    }

    private IEnumerator LazyAddListener()
    {
        yield return new WaitUntil(() => GameGlobalManager.Instance != null);
        GameGlobalManager.Instance.eventCommandHideLoading.AddListener(OnShowAds);
    }

    private void OnDisable()
    {
        foreach (MissionData mission in listMission.missions)
        {
            mission.UnregisterEvent();
        }
        MMEventManager.RemoveListener(this);
        Inventory.onInventoryChangeEvent -= OnInventoryChanged;
        //GameGlobalManager.Instance.eventCommandHideLoading.RemoveListener(OnShowAds);
    }

    public bool CheckNotification() {
        bool notificationEnable = false;
        if (listMission.missions.Find(m => m.canClaim) != null)
        {
            notificationEnable = true;
        }
        return notificationEnable;
    }

    public List<MissionData> GetListMission()
    {
        List<MissionData> missions = new();
        missions = listMission.missions.OrderByDescending(m => m.canClaim).ThenBy(m => m.isClaimed).ToList();
        return missions;
    }

    public void SetCurrentPoints()
    {
        var points = GameDatabase.Instance.playerDataVariable.missionPointVariable.Value;
        GameDatabase.Instance.dataPlayer.Value.inventory.RemoveItem(GameDatabase.Instance.missionPoint, points);
        var curPoints = 0;
        foreach(MissionData mission in listMission.missions)
        {
            if(!mission.canClaim && mission.isClaimed && mission.rewards is ItemInventoryReward inventoryReward)
            {
                curPoints += inventoryReward.amount;
            }
        }
        
        GameDatabase.Instance.dataPlayer.Value.inventory.AddItem(GameDatabase.Instance.missionPoint, curPoints);
    }

    public void OnMMEvent(EnemyDieEvent eventType)
    {
        var enemy = eventType.enemy;
        if (enemy.isBoss)
        {
            eventBossDie?.Raise();
        }
        eventEnemyDie?.Raise();
    }

    public void CountRewards()
    {
        int count = 0;
        foreach(MissionData mission in listMission.missions)
        {
            if (mission.canClaim) count++;
        }

        foreach (MissionData missionReward in listMission.missionRewards)
        {
            if (missionReward.canClaim) count++;
        }
        hasReward.Value = count > 0;
        if(count > 0)
        {
            eventShowNotification?.Raise();
        } else
        {
            eventHideNotification?.Raise();
        }
    }

    private void OnInventoryChanged(BehaviorInventoryEvent info)
    {
        var playerData = GameDatabase.Instance.playerDataVariable.Value;
        if (info.inventory == GameDatabase.Instance.playerDataVariable.Value.Inventory)
        {
            if (info.currentSlot.GetItem() == GameDatabase.Instance.energyItem)
            {
                var energyVariable = playerData.Inventory.GetQuantity(GameDatabase.instance.energyItem);
                if(energyVariable - info.previousQuantity > 1)
                {
                    eventClaimEnergy?.Raise();
                }
            }
            else if (info.currentSlot.GetItem() == GameDatabase.Instance.gemItem)
            {
                //gemVariable.Value = Value.Inventory.GetQuantity(GameDatabase.instance.gemItem);
            }
        }
    }

    private void OnShowAds()
    {
        eventShowAds?.Raise();
    }
}

[Serializable]

public class MissionDataList
{
    public List<MissionData> missionDatas;
}