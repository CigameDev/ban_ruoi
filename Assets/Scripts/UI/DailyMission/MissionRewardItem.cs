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
    [SerializeField] private TMP_Text txtPoint;
    public RewardItemUI rewardItem;
    public MissionData _missionData;
    public GameEvent eventCloseReview;
    public GameObject openBoxTimeline;
    public DailyMissionPanel _panel;
    private DailyMissionPanel Panel
    {
        get
        {
            if (_panel == null)
            {
                _panel = UbhUtil.FindInParents<DailyMissionPanel>(gameObject);
            }
            return _panel;
        }
    }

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
        txtPoint.text = _missionData.missionRequirement.ToString();
    }

    private void OnClaim()
    {
        if (_missionData.canClaim)
        {
            Panel.EnableOverlay(true);
            openBoxTimeline.SetActive(true);
        } else
        {
            if(!rewardPreview.activeSelf)
            {
                eventCloseReview?.Raise();
            }
            rewardPreview.SetActive(!rewardPreview.activeSelf);
        }
    }

    public void ClaimReward()
    {
        Panel.EnableOverlay(false);
        openBoxTimeline.SetActive(false);
        List<IReward> listRewards = new() { _missionData.rewards };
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
    }
}
