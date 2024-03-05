using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LWRewardUI : PopupBase
{
    public LuckyWheelPanel luckyWheelPanel;
    public List<LuckyWheelSlot> rewardSlots;
    public List<RewardItemCard> listRewardCards;
    public List<IconMove> listIconMove;
    public List<RewardItemCard> listRewardItemCards;

    public PopupBase popupIconMove;
    public LWListItemCards popupInfo;

    public Transform topRow;
    public Transform botRow;
    public Transform iconsParent;

    public Button btnClose;

    private void Start()
    {
        btnClose.onClick.AddListener(CloseWheel);
    }

    private void CloseWheel()
    {
        this.Close();
        luckyWheelPanel.Close();
    }

    protected override void OnCompleteShow()
    {
        GetRewardItems();
    }

    protected override void OnCompleteHide()
    {
        base.OnCompleteHide();
        foreach (IconMove icon in listIconMove)
        {
            icon.gameObject.SetActive(false);
            icon.transform.SetParent(iconsParent);
        }
    }

    private void GetRewardItems()
    {
        for (var i = 0; i < rewardSlots.Count; i++)
        {
            var rewardSlot = rewardSlots[i];
            SetRewardImage(rewardSlot, i);
        }
        StartCoroutine(ShowInfo());
    }

    private IEnumerator ShowInfo()
    {
        yield return new WaitForSeconds(2f);
        popupIconMove.Close();
        popupInfo.Open();
        popupInfo.UpdateUI(rewardSlots);
    }

    private void SetRewardImage(LuckyWheelSlot rewardSlot, int imgIndex)
    {
        listIconMove[imgIndex].gameObject.SetActive(true);
        listIconMove[imgIndex].SetPosition(rewardSlot.gameObject.GetComponent<RectTransform>().position);
        listIconMove[imgIndex].SetSpriteIcon(rewardSlot.GetIconSprite());
        if (rewardSlots.Count == 1)
        {
            listIconMove[imgIndex].UpdateScaleTo(3f);
        }
        else
        {
            listIconMove[imgIndex].UpdateScaleTo(1f);
        }
        Action action = () =>
        {
            listIconMove[imgIndex].gameObject.SetActive(true);

            botRow.gameObject.SetActive(rewardSlots.Count > 3);
            
            if (imgIndex < 3)
            {
                listIconMove[imgIndex].transform.SetParent(topRow);
            }else
            {
                listIconMove[imgIndex].transform.SetParent(botRow);
            }
            
        };
        listIconMove[imgIndex].MoveTo(Camera.main.WorldToScreenPoint(Vector3.zero), action);

    }
}
