using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionRewardItem : MonoBehaviour
{
    [SerializeField] private Button btnClaim;
    [SerializeField] private GameObject glow;
    [SerializeField] private Image imageOverlay;
    [SerializeField] private GameObject rewardPreview;
    public RewardItemUI rewardItem;
    public MissionData _missionData;
    public GameEvent eventCloseReview;

    // Start is called before the first frame update
    void Start()
    {
        rewardItem.setData(new RewardData() { reward = _missionData.rewards });
        btnClaim.onClick.AddListener(OnClaim);
    }
    public void UpdateUI()
    {
        _missionData.missionCount = GameDatabase.Instance.playerDataVariable.missionPointVariable.Value;
        _missionData.CheckCondition();
        imageOverlay.gameObject.SetActive(_missionData.isClaimed);
        glow.SetActive(_missionData.canClaim);
    }

    private void OnClaim()
    {
        if (_missionData.canClaim)
        {
            List<IReward> listRewards = new(){ _missionData.rewards };
            PopupInfoRewards popupInfo = new PopupInfoRewards
            {
                rewards = listRewards,
                canMulti = true,
                saveType = RewardClaimTiming.Immediate
            };
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(popupInfo);
            _missionData.ClaimReward();
            UpdateUI();
            if (MissionManager.Instance != null) MissionManager.Instance.CountRewards();
        } else
        {
            if(!rewardPreview.activeSelf)
            {
                eventCloseReview?.Raise();
            }
            rewardPreview.SetActive(!rewardPreview.activeSelf);
        }
    }
}
