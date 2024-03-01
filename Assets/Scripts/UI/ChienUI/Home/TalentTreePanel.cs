using SpaceShip.Core;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentTreePanel : ViewBase
{
    [SerializeField] GameObject normal_Skill;
    [SerializeField] GameObject special_Skill;
    [SerializeField] Transform content;
    [SerializeField] ListTalentItemSO listTalentItemSO;
    [SerializeField] Sprite[] arrSpriteUnlocked;
    [SerializeField] Sprite[] arrSpriteLearned;

    private int idMaxLearnedNormal;
    private int idUnlocked ;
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
        for (int i = listTalentItemSO.listTalentItem.Count - 1; i >= 0; i--)
        {
            GameObject gameObject;
            bool isSpecial = false;
            TalentStatus talentStatus = TalentStatus.Locked;

            if (listTalentItemSO.listTalentItem[i].isSpecial)
            {
                gameObject = Instantiate(special_Skill, content);
                isSpecial = true;
            }
            else
            {
                gameObject = Instantiate(normal_Skill, content);
            }

            TalentTreeItem _item = gameObject.GetComponent<TalentTreeItem>();
            listTalentItems.Insert(0, _item);
            _item.id = i;
            _item.isSpecial = isSpecial;
            if (i <= idUnlocked)
            {
                if (listLearned.Contains(i))
                {
                    talentStatus = TalentStatus.Learned;
                }
                else
                {
                    talentStatus = TalentStatus.Unlocked;
                }

            }    
           
            _item.SetTalentStatus(talentStatus);
            if(talentStatus == TalentStatus.Unlocked)
            {
                VisualUnlocked(_item);
            }   
            else if(talentStatus==TalentStatus.Learned)
            {
                VisualLearned(_item);
            }    
           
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
        item.ShowNoti(false);
    }
    public void VisualUnlocked(TalentTreeItem item)
    {
        item.SetTrunkSprite(arrSpriteLearned[0]);
        item.SetBranchSprite(arrSpriteLearned[1]);
        item.ShowNoti(true);
    }

    public void UnlockItem()
    {
        if (idUnlocked >= totalLevel - 1) return;

        for (int i = idUnlocked - 1; i >= 0; i--)
        {
            if (listTalentItems[i].isSpecial && listTalentItems[i].talentStatus == TalentStatus.Locked)
            {
                VisualUnlocked(listTalentItems[i]);
                listTalentItems[i].SetTalentStatus(TalentStatus.Unlocked);
            }
        }

        for (int i = idUnlocked + 1;i<totalLevel;i++)
        {
            if (listTalentItems[i].isSpecial == false && listTalentItems[i].talentStatus == TalentStatus.Locked)
            {
                VisualUnlocked(listTalentItems[i]);
                listTalentItems[i].SetTalentStatus(TalentStatus.Unlocked);
                idUnlocked = i;
                DataPlayer.SetIdTalentUnlocked(idUnlocked);
                break;
            }
        }

        if (listTalentItems[listTalentItems.Count -1].talentStatus == TalentStatus.Learned)
        {
            idUnlocked = totalLevel - 1;
            DataPlayer.SetIdTalentUnlocked(idUnlocked);
        }
    }    

    
}
