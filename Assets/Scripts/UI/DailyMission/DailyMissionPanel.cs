using I2.Loc;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyMissionPanel : MonoBehaviour
{
    [SerializeField] private int targetHour = 1;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private ScrollRect missionListScrollView;
    [SerializeField] private Image imgOverlay;
    [Header("Missions")]
    public MissionItemUI itemPrefab;
    public List<MissionItemUI> listMissionItem = new();
    public Transform parentTransform;
    
    [Header("Rewards")]
    public List<MissionRewardItem> listMissionRewards = new();
    public Image imgProgression;
    public TMP_Text txtPoint;

    private float timeRemaining;
    private bool timerIsRunning = false;
    // Start is called before the first frame update
    void Start()
    {
        SetCountdownToSpecificTime();
        timerIsRunning = true;
    }

    private void OnEnable()
    {
        UpdateUI();
    }

    private void OnDisable()
    {
        
    }

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateCountdownText();
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateCountdownText();
            }
        }
    }

    private void SetCountdownToSpecificTime()
    {
        // Calculate time remaining until the target hour in UTC
        System.DateTime utcNow = System.DateTime.UtcNow;
        System.DateTime nextTargetTime = utcNow.Date.AddHours(targetHour);

        if (utcNow >= nextTargetTime)
        {
            nextTargetTime = nextTargetTime.AddDays(1);
        }

        timeRemaining = (float)(nextTargetTime - utcNow).TotalSeconds;  // Get total seconds remaining
    }

    private void UpdateCountdownText()
    {
        // Format time remaining as hours, minutes, and seconds
        int hours = (int)(timeRemaining / 3600);
        int minutes = (int)((timeRemaining % 3600) / 60);
        int seconds = (int)(timeRemaining % 60);

        countdownText.text = $"{LocalizationManager.GetTranslation("DailyMission/mission_refresh")} {hours:D2}h {minutes:D2}m {seconds:D2}s";
    }

    public void UpdateUI()
    {
        EnableOverlay(false);
        missionListScrollView.verticalNormalizedPosition = 1;
        var listMission = MissionManager.Instance.GetListMission();
        for (var i = 0; i < listMission.Count; i++)
        {
            var mission = listMission[i];
            if(i >= listMissionItem.Count)
            {
                var item = Instantiate(itemPrefab, parentTransform);
                item.gameObject.SetActive(true);
                listMissionItem.Add(item);
            }
            listMissionItem[i].UpdateUI(mission);
        }

        txtPoint.text = GameDatabase.Instance.playerDataVariable.missionPointVariable.Value.ToString();
        var fillAmount = Mathf.Min(GameDatabase.Instance.playerDataVariable.missionPointVariable.Value / 100f, 1f);
        imgProgression.fillAmount = fillAmount;
        foreach (MissionRewardItem rewardItem in listMissionRewards)
        {
            rewardItem.UpdateUI();
        }
    }

    public void EnableOverlay(bool enable)
    {
        imgOverlay.gameObject.SetActive(enable);
    }
}
