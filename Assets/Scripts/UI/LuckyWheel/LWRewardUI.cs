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

    public GameObject iconMovePrefab;

    public Button btnClose;
    public GameObject txtClose;
    private float offsetY = 230f;
    private Transform canvasTransform;
    private void Start()
    {
        btnClose.onClick.AddListener(CloseWheel);
        var canvas = UbhUtil.FindInParents<Canvas>(gameObject);
        canvasTransform = canvas.transform;
    }

    private void CloseWheel()
    {
        //popupInfo.Close();
        this.Close();
        StartMovingToPlane();
        luckyWheelPanel.Close();
        
        MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, false, 2.5f);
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

    private void StartMovingToPlane()
    {
        for (var i = 0; i < rewardSlots.Count; i++)
        {
            var rewardSlot = rewardSlots[i];
            MoveRewardImageToPlayer(rewardSlot, i);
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
        /*if (rewardSlots.Count == 1)
        {
            listIconMove[imgIndex].UpdateScaleTo(3f);
        }
        else
        {
            listIconMove[imgIndex].UpdateScaleTo(1f);
        }*/
        listIconMove[imgIndex].UpdateScaleTo(1f);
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

    private void MoveRewardImageToPlayer(LuckyWheelSlot rewardSlot, int imgIndex)
    {
        var iconMoveObj = iconMovePrefab.Spawn(canvasTransform, listIconMove[imgIndex].transform.position);
        if(iconMoveObj.TryGetComponent(out IconMove iconMove))
        {
            iconMove.SetSpriteIcon(rewardSlot.GetIconSprite());
            iconMove.gameObject.SetActive(true);
            listRewardItemCards[imgIndex].transform.DOScale(0.75f, 0.3f).OnComplete(
                () => {
                    iconMove.UpdateScaleTo(1f);
                    Action action = () =>
                    {
                        iconMove.gameObject.SetActive(false);
                        var str = String.Format(rewardSlot.GetRewardItem().description, rewardSlot.GetRewardItemAmount());
                        UIManager.Instance.SpawnLevelUptext(str);
                        iconMove.Recycle();
                    };
                    if (PlaneController.Instance != null && PlaneController.Instance.gameObject.activeSelf)
                    {
                        var movePosition = PlaneController.Instance.transform.position;
                        iconMove.MoveTo(movePosition, action);
                    }
                }
            );
        }
    }
}
