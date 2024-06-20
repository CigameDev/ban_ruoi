using DG.Tweening;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LuckyWheelPanel : PopupBase
{
    [SerializeField] private LuckyWheelRewards luckyWheelItem_SO;
    [SerializeField] private List<LuckyWheelSlot> listSlots;

    [Header("UI")]
    [SerializeField] private Button btnSpin;
    [SerializeField] private LWRewardUI popupReward;
    [SerializeField] private Button btnSkipSpin;
    [SerializeField] private Transform textSkipSpin;

    [Header("Firework")]
    [SerializeField] private ParticleSystem fireworkParticle;
    [SerializeField] private float waitStartFirework = 2.5f;

    [Header("Parameters")]
    [SerializeField][Range(0,1)] private float lowRewardRate;
    [SerializeField] [Range(0, 1)] private float midRewardRate;
    [SerializeField] [Range(0, 1)] private float highRewardRate;

    private List<RewardItem> rewardItems = new List<RewardItem>();
    private List<UsedSlot> listUsedSlot;
    private double maxRewardRate;
    private int rewardNumb;
    private List<int> rewardSlots = new();
    private List<IEnumerator> coroutineSpins = new();
    private bool skipSpin;

    private void Start()
    {
        btnSpin.interactable = false;
        btnSpin.onClick.AddListener(Spin);
        btnSkipSpin.onClick.AddListener(SkipSpining);
        foreach(RewardItem item in luckyWheelItem_SO.listRewardItems)
        {
            maxRewardRate += item.rewardChance;
        }
        SetRewardNumbRate();
        PreSpin();
        btnSpin.interactable = true;
        btnSpin.gameObject.SetActive(true);
        EnableTapToSkip(false);
        fireworkParticle.gameObject.SetActive(false);
    }

    private void SetRewardNumbRate()
    {
        var entities = Bgdb_LuckyWheelRewardNumb.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        if (entities[0] == null) return;
        lowRewardRate = entities[0].Bgdb_one_reward;
        midRewardRate = entities[0].Bgdb_three_rewards;
        highRewardRate = entities[0].Bgdb_five_rewards;
    }
    protected override void OnCompleteShow()
    {
        PreSpin();
        btnSpin.interactable = true;
        btnSpin.gameObject.SetActive(true);
        EnableTapToSkip(false);
        ResetSlots();
        UIManager.Instance.SetPlayerControll(false);
        GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.StartLuckyWheel);
    }

    private void OnDisable()
    {
        UIManager.Instance.SetLuckyWheelOpening(false);
        fireworkParticle.gameObject.SetActive(false);
        ResetSlots();
    }

    [Button]
    public void StartParticle()
    {
        fireworkParticle.Stop();
        fireworkParticle.gameObject.SetActive(false);
        fireworkParticle.gameObject.SetActive(true);
        fireworkParticle.Play();
    }

    private void PreSpin()
    {
        System.Random rand = new();
        double randomRate = rand.NextDouble();
        rewardNumb = 0;
        for (var i = 0; i < 10; i++)
        {
            if (randomRate <= highRewardRate)
            {
                rewardNumb = 4;
                break;
            }
            else if (randomRate <= midRewardRate)
            {
                rewardNumb = 2;
                break;
            }
            else
            {
                rewardNumb = 0;
                break;
            }
        }
        rewardSlots.Clear();
        GetRewardList(rewardNumb + 1);
        SetItems();
    }

    private void Spin()
    {
        //ResetSlots();
        skipSpin = false;
        btnSpin.interactable = false;
        btnSpin.gameObject.SetActive(false);
        EnableTapToSkip(true);
        var startOffset = 1;
        var waitStart = 0f;
        if (rewardNumb == 2) startOffset = 3;
        if (rewardNumb == 4)
        {
            StartParticle();
            StartBigRewardEffect();
            waitStart = waitStartFirework;
        }
        coroutineSpins.Clear();
        for (var i = rewardNumb; i > -1; i--)
        {
            IEnumerator spinCoroutine = SpinCoroutine(i * startOffset, rewardSlots[i], waitStart);
            coroutineSpins.Add(spinCoroutine);
            StartCoroutine(spinCoroutine);
        }
        StartCoroutine(FinishCoroutine(waitStart));
    }

    private IEnumerator FinishCoroutine(float waitStart)
    {
        if (waitStart == 0) waitStart = 2f;
        yield return new WaitForSeconds(waitStart);
        yield return new WaitUntil(() => { 
            if(listSlots.FindIndex(slot => slot.GetCurrentState() == "Selecting") > -1)
            {
                return false;
            }
            return true;
        });
        yield return new WaitForSeconds(0.6f);
        OpenRewardPopup();
    }

    private void GetRewardList(int numberOfReward)
    {
        rewardItems.Clear();
        var items = (List<RewardItem>)SerializationUtility.CreateCopy(luckyWheelItem_SO.listRewardItems);
        for (var i = 0; i < numberOfReward; i++)
        {
            var rewardItem = GetRewardSlotIndex(items);
            rewardItems.Add(rewardItem);
        }
        //slots.Clear();
    }

    private RewardItem GetRewardSlotIndex(List<RewardItem> slots)
    {
        double max = maxRewardRate;
        double min = 0f;
        System.Random rand = new();
        double randomRate = rand.NextDouble() * (max - min) + min;
        RewardItem reward = new();
        
        for (var i = 0; i < 100; i++)
        {
            
            reward = GetRewardSlotByRate(randomRate, slots);
            if (reward.id != -1) break;
        }
        return reward;
    }

    private RewardItem GetRewardSlotByRate(double randomRate, List<RewardItem> slots)
    {
        float rate = 0;
        
        foreach (RewardItem reward in luckyWheelItem_SO.listRewardItems)
        {
            rate += reward.rewardChance;
            if (randomRate < rate) { 

                return reward;
            }
        }
        return new RewardItem() { id = -1 };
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

    public void ResetSlots()
    {
        foreach(LuckyWheelSlot slot in listSlots)
        {
            slot.ResetState();
            slot.ChangeState("Start");
        }
    }

    private void SetItems()
    {
        listUsedSlot = Enumerable.Repeat(new UsedSlot(), listSlots.Count).ToList();

        //Sort by results:
        var listRewardItemsFlat = new List<RewardItem>();
        foreach(RewardItem reward in luckyWheelItem_SO.listRewardItems)
        {
            for (var k = 0; k < reward.slotLimit; k++)
            {
                listRewardItemsFlat.Add(reward);
            }
        }
       
        listRewardItemsFlat.OrderBy(d => rewardItems.IndexOf(d)).ToList();
        var i = 0;
        foreach(RewardItem reward in rewardItems)
        {
            var index = 0;
            if (i == 0)
            { // first point		
                listUsedSlot[i] = new UsedSlot()
                {
                    slotIndex = UnityEngine.Random.Range(0, listSlots.Count),
                    rewardItem = reward
                };
                rewardSlots.Add(listUsedSlot[i].slotIndex);
                
            }
            else if (i > 0 && i <= rewardNumb)
            {
                var newSlotIndex = (listUsedSlot[0].slotIndex + (1 * i)) % listSlots.Count;
                listUsedSlot[i] = new UsedSlot()
                {
                    slotIndex = newSlotIndex,
                    rewardItem = reward
                };
                rewardSlots.Add(listUsedSlot[i].slotIndex);
            }
            index = listRewardItemsFlat.FindIndex(r => r.id == reward.id);
            if(index > -1 && index < listRewardItemsFlat.Count) listRewardItemsFlat.RemoveAt(index);
            i++;
        }
        foreach (RewardItem reward in listRewardItemsFlat)
        {
           
            if (i == rewardNumb)
            { // first point		
                listUsedSlot[i] = new UsedSlot()
                {
                    slotIndex = UnityEngine.Random.Range(0, listSlots.Count),
                    rewardItem = reward
                };
                rewardSlots.Add(listUsedSlot[i].slotIndex);
            }
            else
            { // other points								
                while (true)
                {
                    if (i >= listUsedSlot.Count) break;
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

        UpdateUI(listUsedSlot);
    }

    public void UpdateUI(List<UsedSlot> listUsedSlot)
    {
        foreach(UsedSlot usedSlot in listUsedSlot)
        {
            listSlots[usedSlot.slotIndex].UpdateUI(usedSlot.rewardItem);
        }
        for(var i = 0; i < rewardSlots.Count; i++)
        {
            var slot = listSlots[rewardSlots[i]];
            //slot.ChangeState("Selecting");
        }
    }

    private IEnumerator SpinCoroutine(int startIndex, int targetIndex, float waitStart = 0f)
    {
        yield return new WaitForSeconds(waitStart);
        fireworkParticle.Stop();
        var target = 32 + targetIndex - startIndex;
        var x = 0;
        var startSlot = listSlots[startIndex];
        startSlot.ChangeState("Selecting");
        var curSlot = GetSlot(startIndex + (int)x);
        LuckyWheelSlot nextSlot = GetSlot(startIndex + (int)x + 1);
        while (x < target && skipSpin == false)
        {
            yield return new WaitForSeconds(0.1f);
            curSlot = GetSlot(startIndex + (int)x);
            nextSlot = GetSlot(startIndex + (int)x + 1);
            if (rewardNumb == 0)
            {
                curSlot.ChangeState("OutSelecting");
            } else
            {
                curSlot.ChangeState("Start");
            }
            
            nextSlot.ChangeState("Selecting");
            x++;
        }
        nextSlot.ChangeState("Selected");
        yield return new WaitForSeconds(0.5f);
        nextSlot.ChangeState("Finish");
    }

    private void OpenRewardPopup()
    {
        btnSpin.gameObject.SetActive(false);
        EnableTapToSkip(false);
        popupReward.gameObject.SetActive(true);
        var slots = new List<LuckyWheelSlot>();
        for(var i = 0; i < rewardSlots.Count; i++)
        {
            var slotIndex = rewardSlots[i];
            slots.Add(listSlots[slotIndex]);
        }
        popupReward.rewardSlots = slots;
        popupReward.Open();
    }

    public void EnableTapToSkip(bool enable)
    {
        btnSkipSpin.interactable = enable;
        textSkipSpin.gameObject.SetActive(enable);
    }

    public void SkipSpining()
    {
        EnableTapToSkip(false);
        skipSpin = true;
        StopAllCoroutines();
        foreach(LuckyWheelSlot slot in listSlots)
        {
            slot.ChangeState("Start");
        }
        for (var i = rewardNumb; i > -1; i--)
        {
            var curSlot = GetSlot(rewardSlots[i]);
            curSlot.ChangeState("Selected");
        }
        StartCoroutine(FinishCoroutine(1f));
    }

    private void StartBigRewardEffect()
    {
        for (var i = 0; i <= rewardNumb; i++)
        {
            var curSlot = GetSlot(i);
            curSlot.ChangeState("Selecting");
            curSlot.BlinkEffect();
        }
    }

    public void CloseActivePanel()
    {

    }
}

[System.Serializable]
public class UsedSlot
{
    public int slotIndex;
    public RewardItem rewardItem;
}
