using SpaceShip.SO_Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentTreePanel : ViewBase
{
    [SerializeField] GameObject locked_N_Skill, unlocked_N_Skill, owned_N_Skill;
    [SerializeField] GameObject locked_S_Skill, unlocked_S_Skill, owned_S_Skill;
    [SerializeField] Transform content;
    [SerializeField] ListTalentItemSO listTalentItem;
    int idUnlocked = 5;

    private ScrollRect scrollRect;
    protected override void Awake()
    {
        scrollRect = GetComponentInChildren<ScrollRect>();
    }

    private void OnEnable()
    {
       
    }

    private void Start()
    {
       SpawnItem();

        scrollRect.normalizedPosition = new Vector2(0.5f, 5f/10);
    }

    private void SpawnItem()
    {
        for (int i = listTalentItem.listTalentItem.Count -1;i>=0;i--)
        {
            if (listTalentItem.listTalentItem[i].id > idUnlocked)
            {
                //Locked
                if (listTalentItem.listTalentItem[i].isSpecial)
                {
                    Instantiate(locked_S_Skill, content);
                }    
                else
                {
                    Instantiate(locked_N_Skill, content);
                }
            }    
            else if(listTalentItem.listTalentItem[i].id == idUnlocked)
            {
                //Unlocked
                if (listTalentItem.listTalentItem[i].isSpecial)
                {
                    Instantiate(unlocked_S_Skill, content);
                }
                else
                {
                    Instantiate(unlocked_N_Skill, content);
                }
            }    
            else
            {
                //Owned
                if (listTalentItem.listTalentItem[i].isSpecial)
                {
                    Instantiate(owned_S_Skill, content);
                }
                else
                {
                    Instantiate(owned_N_Skill, content);
                }
            }    
        }
        
    }    
}
