using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;
using ScriptableObjectArchitecture;
using SpaceShip.UI;

public class MissionItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text txtPoint;
    [SerializeField] private TMP_Text txtDescription;
    [SerializeField] private TMP_Text txtCount;
    [SerializeField] private Image imgProgression;
    [SerializeField] private Button btnClaim;
    [SerializeField] private Button btnInComplete;
    [SerializeField] private Image imageOverlay;
    public DailyMissionPanel _panel;
    private MissionData _missionData;
    private int missionPoint;

    // Start is called before the first frame update
    void Start()
    {
        btnClaim.onClick.AddListener(OnClaim);
    }

    public void UpdateUI(MissionData mission)
    {
        _missionData = mission;
        if (_missionData.rewards is ItemInventoryReward inventoryReward)
        {
            txtPoint.text = inventoryReward.amount.ToString();
            missionPoint = inventoryReward.amount;
        }
        txtCount.text = $"{mission.missionCount}/{mission.missionRequirement}";
        imgProgression.fillAmount = Mathf.Min(mission.missionCount / mission.missionRequirement, 1f);
    }

    private void OnClaim()
    {
        GameDatabase.Instance.dataPlayer.Value.inventory.AddItem(GameDatabase.Instance.missionPoint, missionPoint);
        List<IReward> listRewards = new List<IReward> { _missionData.rewards };
        PopupInfoRewards popupInfo = new PopupInfoRewards
        {
            rewards = listRewards,
            canMulti = true,
            saveType = RewardClaimTiming.Immediate
        };
        GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);
        _missionData.ClaimReward();
    }
}
