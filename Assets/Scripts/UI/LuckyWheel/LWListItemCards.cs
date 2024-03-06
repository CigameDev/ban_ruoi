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
        for(var i = 0; i < listItemCards.Count; i++)
        {
            var itemCards = listItemCards[i];
            if(i < slots.Count)
            {
                itemCards.gameObject.SetActive(true);
                itemCards.UpdateUI(slots[i].GetRewardItem());
            } else
            {
                itemCards.gameObject.SetActive(false);
            }
        }
    }
}
