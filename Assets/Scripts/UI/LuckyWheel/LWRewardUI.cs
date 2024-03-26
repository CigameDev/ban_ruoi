using com.ootii.Messages;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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
    public TMP_Text txtClose;

    private void Start()
    {
        btnClose.onClick.AddListener(CloseWheel);
    }

    private void CloseWheel()
    {
        popupInfo.Close();
        this.Close();
        luckyWheelPanel.Close();
        MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, false, 1.5f);
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
    }

    protected override void OnCompleteShow()
    {
        btnClose.interactable = false;
        txtClose.gameObject.SetActive(false);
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
        yield return new WaitForSeconds(1.5f);
        popupIconMove.Close();
        popupInfo.Open();
        popupInfo.UpdateUI(rewardSlots);
        yield return new WaitForSeconds(1f);
        btnClose.interactable = true;
        txtClose.gameObject.SetActive(true);
    }

    private void SetRewardImage(LuckyWheelSlot rewardSlot, int imgIndex)
    {
        Debug.Log($"imgIndex {imgIndex}");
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
