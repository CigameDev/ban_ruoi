using SpaceShip.Core;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentTreePanel : ViewBase
{
    [SerializeField] GameObject locked_N_Skill, unlocked_N_Skill, owned_N_Skill;
    [SerializeField] GameObject locked_S_Skill, unlocked_S_Skill, owned_S_Skill;
    [SerializeField] Transform content;
    [SerializeField] ListTalentItemSO listTalentItemSO;
    [SerializeField] Sprite[] arrSpriteUnlocked;
    [SerializeField] Sprite[] arrSpriteLearned;



    private int idUnlocked = 0;
    private int totalLevel;
    private ScrollRect scrollRect;
    private List<TalentTreeItem> listTalentItems = new();


    public List<int> listLearned { get; set; } = new();

    protected override void Awake()
    {
        scrollRect = GetComponentInChildren<ScrollRect>();
        totalLevel = listTalentItemSO.listTalentItem.Count;
        idUnlocked = DataPlayer.alldata.idTalentUnlocked;
        listLearned = DataPlayer.alldata.listIDTalentLearned;
       
        for(int i=0;i< DataPlayer.alldata.listIDTalentLearned.Count;i++)
        {
            Debug.Log("haha " + DataPlayer.alldata.listIDTalentLearned[i]);
        }    
    }

    private void OnEnable()
    {
       
    }

    private void Start()
    {
       SpawnItem();

        scrollRect.normalizedPosition = new Vector2(0.5f, idUnlocked*1.0f/10);
    }

    private void SpawnItem()
    {
        for (int i = listTalentItemSO.listTalentItem.Count -1;i>=0;i--)
        {
            GameObject gameObject;
            bool isSpecial = false;
            TalentStatus talentStatus = TalentStatus.Locked;
            if (listTalentItemSO.listTalentItem[i].id > idUnlocked)
            {
                //Locked
                if (listTalentItemSO.listTalentItem[i].isSpecial)
                {
                    gameObject = Instantiate(locked_S_Skill, content);
                    isSpecial = true;
                }    
                else
                {
                    gameObject = Instantiate(locked_N_Skill, content);
                }
            }    
            else if(listTalentItemSO.listTalentItem[i].id == idUnlocked)
            {
                //Unlocked
                talentStatus = TalentStatus.Unlocked;
                if (listTalentItemSO.listTalentItem[i].isSpecial)
                {
                    gameObject = Instantiate(unlocked_S_Skill, content);
                    isSpecial= true;
                }
                else
                {
                    gameObject = Instantiate(unlocked_N_Skill, content);
                }
            }    
            else
            {
                
                if (listTalentItemSO.listTalentItem[i].isSpecial)
                {
                    isSpecial = true;
                    
                    if(listLearned.Contains(i))
                    {
                        //neu nam trong list da hoc
                        talentStatus = TalentStatus.Learned;
                        gameObject = Instantiate(owned_S_Skill, content);

                    }
                    else
                    {
                        //moi chi mo khoa chu chua hoc
                        talentStatus = TalentStatus.Unlocked;
                        gameObject = Instantiate(unlocked_S_Skill, content);

                    }
                }
                else
                {
                    gameObject = Instantiate(owned_N_Skill, content);
                }
            }    

            TalentTreeItem _item = gameObject.GetComponent<TalentTreeItem>();
            _item.id = i;
            _item.isSpecial = isSpecial;
            _item.SetTalentStatus(talentStatus);
            listTalentItems.Insert(0, _item);
        }
        
    }    

    public void AddIdLearned(int id)
    {
        if (listLearned.Contains(id)) return;
        listLearned.Add(id);
    }    
    public void VisualLearned(TalentTreeItem item)
    {
        item.SetTrunkSprite(arrSpriteLearned[0]);
        item.SetBranchSprite(arrSpriteLearned[1]);
        item.SetLeafSprite(arrSpriteLearned[2]);
    }
    public void VisualUnlocked(TalentTreeItem item)
    {
        item.SetTrunkSprite(arrSpriteUnlocked[0]);
        item.SetBranchSprite(arrSpriteUnlocked[1]);
        item.SetLeafSprite(arrSpriteUnlocked[2]);
    }

    public void Unlock()
    {
        if (idUnlocked >= totalLevel - 1) return;
        for(int i = idUnlocked +1; i < totalLevel;i++)
        {
            VisualUnlocked(listTalentItems[i]);
            listTalentItems[i].SetTalentStatus(TalentStatus.Unlocked);
            if (listTalentItems[i].isSpecial ==false)
            {
                idUnlocked = i;
                DataPlayer.SetIdTalentUnlocked(idUnlocked);
                return;
            }
        }    
    }    
}
