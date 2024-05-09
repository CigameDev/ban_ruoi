using com.ootii.Messages;
using DG.Tweening;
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
    public List<IconMove> listIconMove;
    public List<RewardItemCard> listRewardItemCards;

    public PopupBase popupIconMove;
    public LWListItemCards popupInfo;

    public Transform topRow;
    public Transform botRow;
    public Transform iconsParent;

    public Button btnClose;
    public TMP_Text txtClose;
    private float offsetY = 230f;

    private void Start()
    {
        btnClose.onClick.AddListener(CloseWheel);
    }

    private void CloseWheel()
    {
        //popupInfo.Close();
        this.Close();
        luckyWheelPanel.Close();
        MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, false, 1.5f);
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
        }

        foreach (RewardItemCard card in listRewardItemCards)
        {
            card.gameObject.SetActive(false);
        }
    }

    private void GetRewardItems()
    {
        popupInfo.UpdateUI(rewardSlots);
        
        StartCoroutine(StartMoving(0.5f));
        StartCoroutine(ShowInfo());
    }

    private IEnumerator StartMoving(float delay)
    {
        for (var i = 0; i < rewardSlots.Count; i++)
        {
            var rewardSlot = rewardSlots[i];
            SetRewardImage(rewardSlot, i);
            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator ShowInfo()
    {
        yield return new WaitForSeconds(1.5f);
        //popupIconMove.Close();
        //popupInfo.Open();
        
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
            listIconMove[imgIndex].transform.DOScale(0.75f, 0.5f).OnComplete(
                () => { listRewardItemCards[imgIndex].gameObject.SetActive(true); }
            );           
        };
        var movePosition = GetMovePosition(imgIndex);
        if(listRewardItemCards[imgIndex].TryGetComponent(out RectTransform rect)){
            rect.localPosition = movePosition;
        }
        listIconMove[imgIndex].MoveTo(listRewardItemCards[imgIndex].transform.position, action);
    }

    private Vector3 GetMovePosition(int index)
    {
        var maxY = Mathf.Floor(rewardSlots.Count / 2);
        var posY = (maxY - index) * offsetY;
        return new Vector3(0, posY, 0);
    }
}
