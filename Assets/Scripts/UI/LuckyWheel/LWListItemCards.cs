using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LWListItemCards : PopupBase
{
    public List<RewardItemCard> listItemCards;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void UpdateUI(List<LuckyWheelSlot> slots)
    {
        var listRewardItem = new List<RewardItem>();
        for(var i = 0; i < listItemCards.Count; i++)
        {
            var itemCards = listItemCards[i];
            if(i < slots.Count)
            {
                //itemCards.gameObject.SetActive(true);
                itemCards.UpdateUI(slots[i].GetRewardItem());
                listRewardItem.Add(slots[i].GetRewardItem());
            } else
            {
                itemCards.gameObject.SetActive(false);
            }
        }

        MessageDispatcher.SendMessage(this, EventsMessages.LUCKY_WHEEL_CLAIM_REWARD, listRewardItem, 0f);
    }
}
