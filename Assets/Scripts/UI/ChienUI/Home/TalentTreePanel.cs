using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using System.Collections;
using System.Collections.Generic;
using MEC;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TalentTreePanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GameObject normal_Skill;
    [SerializeField] GameObject special_Skill;
    [SerializeField] Transform content;
    [SerializeField] Material greyScaleMaterial;
    [SerializeField] TextMeshProUGUI skillPointText, evolutionPointText;
    [SerializeField] TalentsSO talentsSO;
    [SerializeField] BaseItem skillPointItem, evoPointItem;
    public List<TalentTreeItem> allTalentItems;
    private int lastIDLearnedNormal;
    private int idUnlocked ;
    private int totalLevel;
    private ScrollRect scrollRect;
    private List<TalentTreeItem> listTalentItems = new();

    public Inventory inventory;
    public BaseItem SkillPointItem => skillPointItem;
    public BaseItem EvoPointItem => evoPointItem;
    public List<int> listIDLearned { get; set; } = new();

    [HideInInspector] public UIElement curPopupBase;
    [HideInInspector]public  int skillPoint, evolutionPoint,goldPoint;

    [SerializeField] Button cheatButton;
    [SerializeField] GameObject cheatObject;
    public UnityAction OnDrawDone;
    private bool _isDrawDone;
    public bool IsDrawDone => _isDrawDone;

    private  void Awake()
    {
        scrollRect = GetComponentInChildren<ScrollRect>();
        totalLevel = talentsSO.allTalents.Count;

        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
       
    }

    private void OnEnable()
    {
        skillPoint = inventory.GetQuantity(skillPointItem);
        evolutionPoint = inventory.GetQuantity(evoPointItem);
        SetSkillPointText();
        SetEvolutionpointText();
    }

    private void Start()
    {

        GetData();
        SpawnItem();
        scrollRect.normalizedPosition = new Vector2(0.5f, idUnlocked * 1.0f / 10);

        cheatButton.onClick.AddListener(OnClickCheatButton);
#if ENABLE_CHEAT
        cheatButton.gameObject.SetActive(true);
#endif

    }

    private void GetData()
    {
        idUnlocked = DataManager.Instance.talentTree.idTalentUnlocked;
        listIDLearned = DataManager.Instance.talentTree.listIDTalentLearned;
        lastIDLearnedNormal = DataManager.Instance.talentTree.lastIDLearnedNormal;
    }    
    private void SpawnItem()
    {
        allTalentItems = new List<TalentTreeItem>();
        for (int i = talentsSO.allTalents.Count - 1; i >= 0; i--)
        {
            GameObject gameObject;
            bool isSpecial = false;
            TalentStatus talentStatus = TalentStatus.Locked;

            if (talentsSO.allTalents[i].isSpecial)
            {
                gameObject = Instantiate(special_Skill, content);
                isSpecial = true;
            }
            else
            {
                gameObject = Instantiate(normal_Skill, content);
            }

            TalentTreeItem _item = gameObject.GetComponent<TalentTreeItem>();
            allTalentItems.Add(_item);
            listTalentItems.Insert(0, _item);
            _item.id = i;
            _item.isSpecial = isSpecial;
            _item.amount = talentsSO.allTalents[i].amount;
            _item.costGold = talentsSO.allTalents[i].costGold;
            _item.costPoint = talentsSO.allTalents[i].costPoint;
            _item.nameSkill = talentsSO.allTalents[i].talentItem.Name;
            _item.des = talentsSO.allTalents[i].talentItem.Description;
            _item.nameCodeI2 = talentsSO.allTalents[i].talentItem.ID;
            _item.iconSprite = talentsSO.allTalents[i].talentItem.GetIcon(0);

            bool isShowBranchLearned = false;
            if (i < idUnlocked)
            {
                if (listIDLearned.Contains(i))
                {
                    talentStatus = TalentStatus.Learned;
                    if(i == lastIDLearnedNormal)
                    {
                        _item.ShowProcessObject(true);
                    }
                }
                else
                {
                    if(i< lastIDLearnedNormal)
                    {
                        talentStatus = TalentStatus.Unlocked;
                        isShowBranchLearned = true;
                    }
                    else
                    {
                        talentStatus = TalentStatus.Locked;
                    }
                }

            }    
            else if(i == idUnlocked)
            {
                talentStatus = TalentStatus.Unlocked;
            }
            else
            {
                talentStatus = TalentStatus.Locked;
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
            else
            {
                VisualLocked(_item);
            }    
           if(isShowBranchLearned)
            {
                VisualTrunkLearned(_item);
            }
        }

        _isDrawDone = true;
        OnDrawDone?.Invoke();
        Timing.CallDelayed(1f, () =>
        {
        });
    }    

    public void AddIdLearned(int id)
    {
        if (listIDLearned.Contains(id)) return;
        DataManager.Instance.talentTree.listIDTalentLearned.Add(id);
        DataManager.Instance.SaveData();
    }    

    public void VisualTrunkLearned(TalentTreeItem item)
    {
        item.ShowTrunkLearned();
    }    
    public void VisualLearned(TalentTreeItem item)
    {
        item.VisualLearned();
    }
    public void VisualUnlocked(TalentTreeItem item)
    {
        item.VisualUnlocked();
    }

    public void VisualLocked(TalentTreeItem item)
    {
       // item.SetMaterial(greyScaleMaterial);
        item.VisualLock();

    }
    public void UnlockItem()
    {
        if (idUnlocked >= totalLevel) return;

        for (int i = idUnlocked - 1; i >= 0; i--)
        {
            if (listTalentItems[i].isSpecial && listTalentItems[i].talentStatus == TalentStatus.Locked)
            {
                VisualUnlocked(listTalentItems[i]);
                VisualTrunkLearned(listTalentItems[i]);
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
                //playerDataVariable.Value.idTalentUnlocked = idUnlocked;
                //playerDataVariable.Raise();

                DataManager.Instance.talentTree.idTalentUnlocked = idUnlocked;
                DataManager.Instance.SaveData();
                break;
            }
        }

        if (listTalentItems[listTalentItems.Count -1].talentStatus == TalentStatus.Learned)
        {
            idUnlocked = totalLevel ;//ngoai pham vi 
            //playerDataVariable.Value.idTalentUnlocked = idUnlocked;
            //playerDataVariable.Raise();

            DataManager.Instance.talentTree.idTalentUnlocked = idUnlocked;
            DataManager.Instance.SaveData();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (curPopupBase != null)
        {
            curPopupBase.close();
            curPopupBase = null;
        }
    }

    public void SetSkillPointText()
    {
        skillPointText.text = $"{inventory.GetQuantity(skillPointItem)}";
    }    

    public void SetEvolutionpointText()
    {
        //evolutionPointText.text = evolutionPoint.ToString();
        evolutionPointText.text = $"{inventory.GetQuantity(evoPointItem)}";
    }    

    public void HideProcessObjectIndex(int  index)
    {
        listTalentItems[index].ShowProcessObject(false);
    }

    //public bool EnoughGold(TalentTreeItem talentTreeItem)
    //{
    //    if (DataManager.Instance.currency.goldNumber < talentTreeItem.costGold) return false;
    //    return true;
    //}

    //public bool EnoughPoint(TalentTreeItem talentTreeItem)
    //{
    //    if (talentTreeItem.isSpecial)
    //    {
    //        if (DataManager.Instance.currency.evolutionPointNumber < talentTreeItem.costPoint) return false;
    //    }
    //    else
    //    {
    //        if (DataManager.Instance.currency.skillPointNumber < talentTreeItem.costPoint) return false;
    //    }
    //    return true;
    //}
    private void OnClickCheatButton()
    {
#if ENABLE_CHEAT
        cheatObject.SetActive(true);
#endif
    }
    private void OnDestroy()
    {
        cheatButton.onClick.RemoveListener(OnClickCheatButton);

    }

    public int GetQuantitySkillPoint()
    {
        return inventory.GetQuantity(skillPointItem);
    }  
    public int GetQuantityEvoPoint()
    {
        return inventory.GetQuantity(evoPointItem);
    }    
}
