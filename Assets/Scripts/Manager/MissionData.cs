using System.Collections.Generic;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

[CreateAssetMenu(fileName = "Mission", menuName = "Mission/MissionSO")]
public class MissionData : ScriptableObject
{
    public string mission_descripion;
    public int missionCount;
    public int missionRequirement;
    [SerializeReference]
    public IReward rewards;
    public GameEvent gameEvent;
    public string i2CodeName;

    public bool canClaim;
    public bool isClaimed;

    private MissionManager missionManager;

    public void OnInit(MissionManager manager)
    {
        missionManager = manager;
    }

    public void RegisterEvent() {
        UnregisterEvent();
        gameEvent.AddListener(OnEventRaise);
    }

    public void UnregisterEvent()
    {
        gameEvent.RemoveListener(OnEventRaise);
    }

    public void OnEventRaise()
    {
        missionCount++;
        CheckCondition();
    }

    public void ClaimReward()
    {
        isClaimed = true;
        canClaim = false;


    }

    public void CheckCondition()
    {
        if(missionCount >= missionRequirement && !isClaimed)
        {
            missionManager.SetNotification();
            canClaim = true;
        }
    }

    public void Reset()
    {
        missionCount = 0;
        canClaim = false;
        isClaimed = false;
    }
}
