using DG.Tweening;
using Ilumisoft.VisualStateMachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LuckyWheelSlot : MonoBehaviour
{
    public StateMachine stateMachine;
    public Image imgIcon;
    public TMP_Text txtAmount;

    public Image borderHightlight;
    public Image glowHightlight;

    private RewardItem _item;
    private int _itemAmount;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void UpdateUI(RewardItem rewardItem)
    {
        _item = rewardItem;
        _itemAmount = Random.Range(rewardItem.amountMin, rewardItem.amountMax);
        imgIcon.sprite = _item.icon;
    }

    public void ChangeState(string name)
    {
        if (stateMachine.CurrentState == "Selected") return;
        stateMachine.TriggerByState(name);
    }

    public void ResetState()
    {
        stateMachine.Restart();
    }

    public Sprite GetIconSprite()
    {
        return _item.icon;
    }

    public string GetCurrentState()
    {
        return stateMachine.CurrentState;
    }

    public RewardItem GetRewardItem()
    {
        return _item;
    }

    public int GetRewardItemAmount()
    {
        return _itemAmount;
    }

    public void BlinkEffect()
    {
        borderHightlight.DOFade(0.1f, 0.3f).SetLoops(5, LoopType.Yoyo).OnComplete( () => {
            ChangeState("Start");
        });
    }
}
