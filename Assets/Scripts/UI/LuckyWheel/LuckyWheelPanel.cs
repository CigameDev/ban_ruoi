using DG.Tweening;
using Sirenix.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LuckyWheelPanel : PopupBase
{
    [SerializeField] private LuckyWheelRewards luckyWheelItem_SO;
    [SerializeField] private List<LuckyWheelSlot> listSlots;

    [Header("UI")]
    [SerializeField] private Button btnSpin;

    [Header("Parameters")]
    [SerializeField][Range(0,1)] private float lowRewardRate;
    [SerializeField] [Range(0, 1)] private float midRewardRate;
    [SerializeField] [Range(0, 1)] private float highRewardRate;

    private List<int> rewardSlots = new List<int>();
    private List<UsedSlot> listUsedSlot;
    private void Start()
    {
        SetItems();
        btnSpin.onClick.AddListener(Spin);
    }

    protected override void OnCompleteShow()
    {
        SetItems();
    }

    private void Spin()
    {
        
        System.Random rand = new();
        double randomRate = rand.NextDouble();
        var itemNumb = 0;
        for(var i = 0; i < 10; i++)
        {
            if(randomRate <= highRewardRate)
            {
                itemNumb = 4;
                break;
            } else if(randomRate <= midRewardRate)
            {
                itemNumb = 2;
                break;
            } else
            {
                itemNumb = 0;
                break;
            }
        }
        GetRewardList(itemNumb + 1);
        List<LuckyWheelSlot> slots = new List<LuckyWheelSlot>();
        foreach(LuckyWheelSlot slot in slots)
        {

        }
        for(var i = itemNumb; i > -1; i--)
        {
            StartCoroutine(SpinCoroutine(i));
        }
    }

    private void GetRewardList(int numberOfReward)
    {
        rewardSlots.Clear();
        for (var i = 0; i < numberOfReward; i++)
        {
            var index = GetRewardSlotIndex(numberOfReward);
            if(index > -1)rewardSlots.Add(index);
        }
    }

    private int GetRewardSlotIndex(int limit)
    {
        float rate = 0;
        System.Random rand = new();
        double randomRate = rand.NextDouble();
        var slots = (List<UsedSlot>)SerializationUtility.CreateCopy(listUsedSlot);
        foreach (RewardItem reward in luckyWheelItem_SO.listRewardItems)
        {
            rate += reward.rewardChance;
            if (randomRate < rate)
            {
                var slotIndex = slots.FindIndex(s => s.rewardItem.Equals(reward));
                if (!rewardSlots.Contains(slotIndex)) return slotIndex;
                
            }
        }
        return -1;
    }

    public LuckyWheelSlot GetSlot(int index)
    {
        if (index < listSlots.Count)
        {
            return listSlots[index];
        }
        else
        {
            return listSlots[index % listSlots.Count];
        }
    }

    private void SetItems()
    {
        listUsedSlot = Enumerable.Repeat(new UsedSlot(), listSlots.Count).ToList();
        var i = 0;
        foreach(RewardItem reward in luckyWheelItem_SO.listRewardItems)
        {
            for(var k = 0; k < reward.slotLimit; k++)
            {
                if (listUsedSlot.Count == 0)
                { // first point		
                    listUsedSlot[i] = new UsedSlot() {
                        slotIndex = UnityEngine.Random.Range(0, listSlots.Count),
                        rewardItem = reward
                    };
                }
                else
                { // other points								
                    while (true)
                    {
                        listUsedSlot[i] = new UsedSlot()
                        {
                            slotIndex = UnityEngine.Random.Range(0, listSlots.Count),
                            rewardItem = reward
                        };
                        // check overlap
                        int j = i - 1;
                        bool overlap = false;

                        while (j >= 0)
                        {
                            if (listUsedSlot[i].slotIndex == listUsedSlot[j].slotIndex)
                            {
                                overlap = true;
                                break;
                            }
                            j--;
                        }
                        if (overlap == false)
                            break;
                    }
                }
                i++;
            }
        }
        UpdateUI(listUsedSlot);
    }

    public void UpdateUI(List<UsedSlot> listUsedSlot)
    {
        foreach(UsedSlot usedSlot in listUsedSlot)
        {
            listSlots[usedSlot.slotIndex].UpdateUI(usedSlot.rewardItem);
        }
    }

    private IEnumerator SpinCoroutine(int startIndex)
    {
        var target = 32;
        var x = 0;
        var startSlot = listSlots[startIndex];
        startSlot.ChangeState("Selecting");
        var curSlot = GetSlot(startIndex + (int)x);
        LuckyWheelSlot nextSlot = GetSlot(startIndex + (int)x + 1);
        while (x < target)
        {
            yield return new WaitForSeconds(0.1f);
            curSlot = GetSlot(startIndex + (int)x);
            nextSlot = GetSlot(startIndex + (int)x + 1);
            curSlot.ChangeState("Start");
            nextSlot.ChangeState("Selecting");
            x++;
        }
        nextSlot.ChangeState("Selected");
    }
}

[System.Serializable]
public class UsedSlot
{
    public int slotIndex;
    public RewardItem rewardItem;
}
